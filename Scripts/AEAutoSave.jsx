(function () {
    var g = $.global;

    if (g.AEAutoSave && g.AEAutoSave.running)
        return;

    var folder = $.getenv("LOCALAPPDATA") + "/AEAutoSave";

    g.AEAutoSave = {
        running: true,
        enabled: false,
        smartMode: true,

        interval: 60000,
        idleDelay: 5000,

        path: "",
        revision: -1,
        lastEdit: 0,
        lastSave: 0,
        retryAfter: 0,
        task: null,

        log: function (type, message) {
            try {
                var f = new File(folder + "/events.log");

                f.encoding = "UTF-8";

                if (!f.open("a")) return;

                var d = new Date();

                function pad(n) {
                    return n < 10 ? "0" + n : "" + n;
                }

                var stamp =
                    pad(d.getDate()) + "." +
                    pad(d.getMonth() + 1) + "." +
                    d.getFullYear() + " " +
                    pad(d.getHours()) + ":" +
                    pad(d.getMinutes()) + ":" +
                    pad(d.getSeconds());

                message = String(message).replace(/[\r\n|]/g, " ");

                f.writeln(type + "|" + stamp + "|" + message);
                f.close();

            } catch (e) {}
        },

        readSettings: function () {
            var f = new File(folder + "/settings.json");

            if (!f.exists) return false;

            f.encoding = "UTF-8";

            if (!f.open("r")) return false;

            var text = f.read();
            f.close();

            function get(key) {
                var re = new RegExp(
                    '"' + key +
                    '"\\s*:\\s*(true|false|\\d+)(?=\\s*[,}])'
                );

                var match = text.match(re);

                if (!match) return null;
                if (match[1] === "true") return true;
                if (match[1] === "false") return false;

                return Number(match[1]);
            }

            var enabled = get("Enabled");
            var smart = get("SmartMode");
            var interval = get("IntervalMs");
            var delay = get("IdleDelayMs");

            if (typeof enabled !== "boolean" ||
                typeof smart !== "boolean" ||
                typeof interval !== "number" ||
                typeof delay !== "number" ||
                interval < 1000 ||
                delay < 0)
                return false;

            this.enabled = enabled;
            this.smartMode = smart;
            this.interval = interval;
            this.idleDelay = delay;

            return true;
        },

        save: function (project) {
            var file = project.file;

            if (!file || !file.exists)
                throw new Error("Исходный файл не найден.");

            var name = file.name.replace(/\.aep$/i, "");

            var dir = new Folder(
                file.parent.fsName + "/AEAutoSave Backups"
            );

            if (!dir.exists && !dir.create())
                throw new Error("Не удалось создать папку копий.");

            var backup = new File(
                dir.fsName + "/" + name + "_backup.aep"
            );

            var temp = new File(
                dir.fsName + "/" + name + "_pending.aep"
            );

            var old = new File(
                dir.fsName + "/" + name + "_previous.aep"
            );

            if (temp.exists || old.exists)
                throw new Error(
                    "В папке копий остались временные файлы. " +
                    "Проверьте их вручную."
                );

            if (!file.copy(temp))
                throw new Error("Не удалось создать копию.");

            if (!temp.exists || temp.length !== file.length)
                throw new Error("Размер копии не совпадает.");

            project.save();

            if (project.dirty === true)
                throw new Error("Проект не сохранён.");

            var targetName = backup.name;
            var hadBackup = backup.exists;

            if (hadBackup && !backup.rename(old.name))
                throw new Error("Не удалось обновить копию.");

            if (!temp.rename(targetName)) {
                if (hadBackup)
                    old.rename(targetName);

                throw new Error("Не удалось заменить копию.");
            }

            if (hadBackup && old.exists && !old.remove())
                throw new Error("Не удалось удалить старую копию.");

            this.lastSave = new Date().getTime();
            this.revision = project.revision;

            this.log("SAVE", File.decode(file.name));
        },

        check: function () {
            if (!this.running) return;

            try {
                if (!this.readSettings()) return;
                if (!this.enabled) return;

                var now = new Date().getTime();

                if (now < this.retryAfter) return;

                var p = app.project;

                if (!p || !p.file) {
                    this.path = "";
                    return;
                }

                if (!/\.aep$/i.test(p.file.name))
                    return;

                if (p.file.parent.name === "AEAutoSave Backups")
                    return;

                if (this.path !== p.file.fsName) {
                    this.path = p.file.fsName;
                    this.revision = p.revision;
                    this.lastSave = now;
                    this.lastEdit = now;
                    return;
                }

                if (this.revision !== p.revision) {
                    this.revision = p.revision;
                    this.lastEdit = now;
                }

                if (!p.dirty) return;

                if (p.renderQueue.rendering) return;

                if (now - this.lastSave < this.interval)
                    return;

                if (this.smartMode &&
                    now - this.lastEdit < this.idleDelay)
                    return;

                this.save(p);

            } catch (e) {
                this.log("ERROR", e.toString());

                this.retryAfter =
                    new Date().getTime() + 60000;
            }
        }
    };

    g.AEAutoSave.task = app.scheduleTask(
        "$.global.AEAutoSave.check()",
        1000,
        true
    );
})();