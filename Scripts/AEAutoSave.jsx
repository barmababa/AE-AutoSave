// AE AutoSave v0.4.0 Alpha
// envxw

(function () {

    var g = $.global;

    if (g.AEAutoSave &&
        g.AEAutoSave.running &&
        g.AEAutoSave.task !== null) {

        try {
            app.cancelTask(g.AEAutoSave.task);
        } catch (e) {}

        g.AEAutoSave.running = false;
    }

    var root = $.getenv("LOCALAPPDATA") +
        "/AEAutoSave";

    function timestamp() {
        return new Date().getTime();
    }

    function readText(path) {
        var f = new File(path);

        if (!f.exists)
            return null;

        f.encoding = "UTF-8";

        if (!f.open("r"))
            return null;

        try {
            return f.read();
        } finally {
            f.close();
        }
    }

    function pad(n, length) {
        var result = String(n);

        while (result.length < length)
            result = "0" + result;

        return result;
    }

    function decodedName(file) {
        try {
            return File.decode(file.name);
        } catch (e) {
            return file.name;
        }
    }

    function escapeRegex(text) {
        return text.replace(
            /[.*+?^${}()|[\]\\]/g,
            "\\$&"
        );
    }

    g.AEAutoSave = {

        version: "0.4.0",

        running: true,
        enabled: false,
        smartMode: true,

        task: null,
        busy: false,

        interval: 60000,
        idleDelay: 5000,
        backupCount: 3,

        heartbeatTimeout: 5000,

        path: "",
        revision: -1,

        lastEdit: 0,
        lastSave: 0,

        retryAfter: 0,
        renderUntil: 0,

        connected: false,

        log: function (type, message) {

            var f = null;

            try {
                f = new File(root + "/events.log");

                f.encoding = "UTF-8";

                if (!f.open("a"))
                    return;

                var d = new Date();

                var stamp =
                    pad(d.getDate(), 2) + "." +
                    pad(d.getMonth() + 1, 2) + "." +
                    d.getFullYear() + " " +
                    pad(d.getHours(), 2) + ":" +
                    pad(d.getMinutes(), 2) + ":" +
                    pad(d.getSeconds(), 2);

                message = String(message)
                    .replace(/[\r\n|]/g, " ");

                f.writeln(
                    type + "|" +
                    stamp + "|" +
                    message
                );

            } catch (e) {
            } finally {
                if (f) {
                    try {
                        f.close();
                    } catch (ignored) {}
                }
            }
        },

        heartbeatAlive: function () {

            try {
                var text = readText(
                    root + "/heartbeat.txt"
                );

                if (text === null)
                    return false;

                text = text.replace(/^\s+|\s+$/g, "");

                if (!/^\d{13}$/.test(text))
                    return false;

                var value = Number(text);

                var age = timestamp() - value;

                return isFinite(value) &&
                       age >= 0 &&
                       age <= this.heartbeatTimeout;

            } catch (e) {
                return false;
            }
        },

        readSettings: function () {

            var text = readText(
                root + "/settings.json"
            );

            if (text === null)
                return false;

            function get(key) {

                var re = new RegExp(
                    '"' + key +
                    '"\\s*:\\s*(true|false|\\d+)(?=\\s*[,}])'
                );

                var match = text.match(re);

                if (!match)
                    return null;

                if (match[1] === "true")
                    return true;

                if (match[1] === "false")
                    return false;

                return Number(match[1]);
            }

            var enabled = get("Enabled");
            var smart = get("SmartMode");
            var interval = get("IntervalMs");
            var delay = get("IdleDelayMs");
            var count = get("BackupCount");

            if (typeof enabled !== "boolean" ||
                typeof smart !== "boolean" ||
                typeof interval !== "number" ||
                typeof delay !== "number" ||
                typeof count !== "number")
                return false;

            if (interval < 1000 ||
                interval > 2147483647 ||
                delay < 0 ||
                delay > 600000 ||
                count < 1 ||
                count > 10)
                return false;

            this.enabled = enabled;
            this.smartMode = smart;
            this.interval = interval;
            this.idleDelay = delay;
            this.backupCount = count;

            return true;
        },

        renderBlocked: function (project) {

            try {
                if (!project)
                    return true;

                var queue = project.renderQueue;

                if (!queue)
                    return true;

                if (queue.rendering !== false) {

                    this.renderUntil =
                        timestamp() + 5000;

                    return true;
                }

                if (timestamp() < this.renderUntil)
                    return true;

                return false;

            } catch (e) {

                this.renderUntil =
                    timestamp() + 5000;

                return true;
            }
        },

        canSave: function (project, expectedPath) {

            if (!this.running)
                return false;

            if (!this.heartbeatAlive())
                return false;

            if (!this.readSettings() ||
                !this.enabled)
                return false;

            if (this.renderBlocked(project))
                return false;

            if (!project.file ||
                project.file.fsName !== expectedPath)
                return false;

            if (project.dirty !== true)
                return false;

            if (this.smartMode &&
                project.revision !== this.revision) {

                this.revision = project.revision;
                this.lastEdit = timestamp();

                return false;
            }

            if (this.smartMode &&
                timestamp() - this.lastEdit <
                this.idleDelay)
                return false;

            if (timestamp() - this.lastSave <
                this.interval)
                return false;

            return true;
        },

                isManagedProject: function (file) {

            if (!file || !file.parent)
                return false;

            var base = decodedName(file)
                .replace(/\.aep$/i, "");

            var parentName = decodedName(file.parent);

            if (base.toLowerCase() !==
                parentName.toLowerCase())
                return false;

            var backups = new Folder(
                file.parent.absoluteURI +
                "/Backups"
            );

            return backups.exists;
        },

        handleOrganizeRequest: function (project) {

            var request = new File(
                root + "/organize.request"
            );

            if (!request.exists)
                return false;

            var raw = readText(request.fsName);

            if (!raw)
                return false;

            var parts = raw.split(/\r?\n/);

            if (parts.length !== 3) {
                request.remove();
                return false;
            }

            var created = Number(parts[0]);

            var age = timestamp() - created;

            if (!isFinite(created) ||
                age < 0 ||
                age > 30000) {

                request.remove();

                return false;
            }

            if (!this.heartbeatAlive() ||
                this.renderBlocked(project))
                return false;

            if (!request.remove())
                return false;

            var english = parts[1] === "en";

            function tr(ru, en) {
                return english ? en : ru;
            }

            try {

                if (!project || !project.file) {

                    alert(tr(
                        "Сначала сохраните проект вручную.",
                        "Save your project manually first."
                    ));

                    return true;
                }

                if (!/\.aep$/i.test(project.file.name)) {

                    alert(tr(
                        "Поддерживаются только проекты .aep.",
                        "Only .aep projects are supported."
                    ));

                    return true;
                }

                var original = project.file;

                var originalPath = original.fsName;

                var currentFolder =
                    decodedName(original.parent)
                    .toLowerCase();

                if (currentFolder === "backups" ||
                    currentFolder ===
                    "aeautosave backups") {

                    alert(tr(
                        "Нельзя переносить резервную копию напрямую.",
                        "Do not organize a backup directly."
                    ));

                    return true;
                }

                var rootPath = decodeURIComponent(
                    parts[2]
                );

                var library = new Folder(rootPath);

                if (!library.exists) {

                    alert(tr(
                        "Папка проектов недоступна.",
                        "Project library is unavailable."
                    ));

                    return true;
                }

                var name = decodedName(original);

                var base = name.replace(
                    /\.aep$/i,
                    ""
                );

                if (!base ||
                    base === "." ||
                    base === ".." ||
                    /[\\\/:*?"<>|]/.test(base) ||
                    /[. ]$/.test(base)) {

                    throw new Error(tr(
                        "Недопустимое название проекта.",
                        "Invalid project name."
                    ));
                }

                var folder = new Folder(
                    library.absoluteURI + "/" +
                    encodeURIComponent(base)
                );

                var target = new File(
                    folder.absoluteURI + "/" +
                    encodeURIComponent(name)
                );

                var backups = new Folder(
                    folder.absoluteURI + "/Backups"
                );

                if (target.fsName.toLowerCase() ===
                    originalPath.toLowerCase()) {

                    if (!backups.exists &&
                        !backups.create()) {

                        throw new Error(tr(
                            "Невозможно создать папку Backups.",
                            "Cannot create Backups folder."
                        ));
                    }

                    alert(tr(
                        "Проект уже находится в библиотеке.",
                        "Project is already in the library."
                    ));

                    return true;
                }

                if (folder.exists || target.exists) {

                    alert(tr(
                        "Папка с таким названием уже существует.\n" +
                        "Существующие файлы не изменены.\n\n" +
                        folder.fsName,

                        "A folder with this name already exists.\n" +
                        "Existing files were not changed.\n\n" +
                        folder.fsName
                    ));

                    return true;
                }

                var question = tr(
                    "Организовать текущий проект?\n\n" +
                    "Исходный файл:\n" +
                    originalPath +
                    "\n\nНовое расположение:\n" +
                    target.fsName +
                    "\n\nИсходный файл останется на месте." +
                    "\nМедиафайлы перемещаться не будут." +
                    "\n\nПродолжить?",

                    "Organize current project?\n\n" +
                    "Original file:\n" +
                    originalPath +
                    "\n\nNew location:\n" +
                    target.fsName +
                    "\n\nThe original file will be preserved." +
                    "\nMedia files will not be moved." +
                    "\n\nContinue?"
                );

                if (!confirm(question))
                    return true;

                if (!this.heartbeatAlive() ||
                    !this.readSettings() ||
                    !this.enabled ||
                    this.renderBlocked(project)) {

                    alert(tr(
                        "Операция приостановлена. Повторите позже.",
                        "Operation paused. Try again later."
                    ));

                    return true;
                }

                if (!project.file ||
                    project.file.fsName !== originalPath)
                    return true;

                if (folder.exists ||
                    !folder.create()) {

                    throw new Error(tr(
                        "Не удалось создать папку проекта.",
                        "Cannot create project folder."
                    ));
                }

                if (!backups.create()) {

                    throw new Error(tr(
                        "Не удалось создать папку Backups.",
                        "Cannot create Backups folder."
                    ));
                }

                if (target.exists) {

                    throw new Error(tr(
                        "Файл назначения уже существует.",
                        "Destination file already exists."
                    ));
                }

                if (!this.heartbeatAlive() ||
                    this.renderBlocked(project))
                    return true;

                // Save As через API After Effects.
                // Исходный файл не удаляется.

                project.save(target);

                if (!project.file ||
                    project.file.fsName.toLowerCase() !==
                    target.fsName.toLowerCase() ||
                    !target.exists ||
                    target.length <= 0 ||
                    project.dirty !== false) {

                    throw new Error(tr(
                        "After Effects не подтвердил сохранение.",
                        "After Effects did not confirm saving."
                    ));
                }

                this.path = project.file.fsName;

                this.lastSave = timestamp();
                this.lastEdit = timestamp();

                this.revision = project.revision;

                this.log(
                    "ORGANIZE",
                    decodedName(project.file)
                );

                alert(tr(
                    "Проект успешно организован!\n\n" +
                    target.fsName,

                    "Project successfully organized!\n\n" +
                    target.fsName
                ));

                return true;

            } catch (e) {

                this.log(
                    "ERROR",
                    e.toString()
                );

                alert(
                    "AE AutoSave\n\n" +
                    e.toString()
                );

                return true;
            }
        },

        backupFolder: function (file) {

            if (this.isManagedProject(file)) {

                return new Folder(
                    file.parent.absoluteURI +
                    "/Backups"
                );
            }


            var folder = new Folder(
                file.parent.fsName +
                "/AEAutoSave Backups"
            );

            if (!folder.exists && !folder.create())
                throw new Error(
                    "Cannot create backup directory."
                );

            return folder;
        },

        makeBackupName: function (base) {

            var d = new Date();

            var stamp =
                d.getFullYear() +
                pad(d.getMonth() + 1, 2) +
                pad(d.getDate(), 2) +
                "_" +
                pad(d.getHours(), 2) +
                pad(d.getMinutes(), 2) +
                pad(d.getSeconds(), 2) +
                "_" +
                pad(d.getMilliseconds(), 3);

            return base +
                "_backup_" +
                stamp +
                ".aep";
        },

        rotateBackups: function (
            folder,
            base,
            currentPath,
            project
        ) {

            var pattern = new RegExp(
                "^" +
                escapeRegex(base) +
                "_backup_\\d{8}_\\d{6}_\\d{3}\\.aep$",
                "i"
            );

            var all = folder.getFiles();

            var copies = [];

            for (var i = 0; i < all.length; i++) {

                var f = all[i];

                if (!(f instanceof File))
                    continue;

                if (!pattern.test(decodedName(f)))
                    continue;

                copies.push(f);
            }

            copies.sort(function (a, b) {

                var x = decodedName(a);
                var y = decodedName(b);

                if (x < y) return -1;
                if (x > y) return 1;

                return 0;
            });

            var excess =
                copies.length - this.backupCount;

            for (var j = 0;
                 j < copies.length && excess > 0;
                 j++) {

                if (!this.heartbeatAlive())
                    return;

                if (this.renderBlocked(project))
                    return;

                var candidate = copies[j];

                if (candidate.fsName === currentPath)
                    continue;

                if (!candidate.exists)
                    continue;

                if (!candidate.remove()) {

                    this.log(
                        "ERROR",
                        "Cannot remove old backup: " +
                        decodedName(candidate)
                    );

                    return;
                }

                excess--;
            }
        },

        save: function (project) {

            var file = project.file;

            if (!file || !file.exists)
                throw new Error(
                    "Original project file not found."
                );

            var expectedPath = file.fsName;

            // Проверка перед созданием копии.

            if (!this.canSave(
                project,
                expectedPath
            ))
                return;

            var folder = this.backupFolder(file);

            var base = decodedName(file)
                .replace(/\.aep$/i, "");

            var name = this.makeBackupName(base);

            var backup = new File(
                folder.fsName + "/" + name
            );

            var pending = new File(
                folder.fsName + "/" +
                name + ".pending"
            );

            if (pending.exists || backup.exists)
                throw new Error(
                    "Backup file already exists."
                );

            var originalSize = file.length;

            if (originalSize <= 0)
                throw new Error(
                    "Original project file is empty."
                );

            if (this.renderBlocked(project) ||
                !this.heartbeatAlive())
                return;

            if (!file.copy(pending))
                throw new Error(
                    "Backup copy failed."
                );

            if (!pending.exists ||
                pending.length !== originalSize)
                throw new Error(
                    "Backup size mismatch."
                );

            // Повторная проверка после копирования.

            if (!this.canSave(
                project,
                expectedPath
            )) {

                // Проект ещё не сохранялся.
                // Удаляем только созданную временную копию.

                if (pending.exists)
                    pending.remove();

                return;
            }

            // Последняя проверка прямо перед save().

            if (!this.heartbeatAlive() ||
                this.renderBlocked(project)) {

                if (pending.exists)
                    pending.remove();

                return;
            }

            project.save();

            if (project.dirty !== false)
                throw new Error(
                    "After Effects did not confirm saving."
                );

            if (!project.file ||
                project.file.fsName !== expectedPath ||
                !project.file.exists ||
                project.file.length <= 0)
                throw new Error(
                    "Saved project verification failed."
                );

            this.lastSave = timestamp();
            this.revision = project.revision;

            // Предыдущие резервные копии пока не удалены.

            if (!pending.rename(backup.name))
                throw new Error(
                    "Cannot finalize backup. " +
                    "The pending copy has been preserved."
                );

            var completed = new File(
                folder.fsName + "/" + name
            );

            if (!completed.exists ||
                completed.length !== originalSize)
                throw new Error(
                    "Final backup verification failed."
                );

            this.log(
                "SAVE",
                decodedName(file)
            );

            // Только после успешного сохранения
            // и подтверждения новой копии.

            if (this.heartbeatAlive() &&
                !this.renderBlocked(project)) {

                this.rotateBackups(
                    folder,
                    base,
                    completed.fsName,
                    project
                );
            }
        },

        check: function () {

            if (!this.running || this.busy)
                return;

            this.busy = true;

            try {

                // Без приложения ничего не сохраняем.

                if (!this.heartbeatAlive()) {

                    this.connected = false;
                    return;
                }

                var now = timestamp();

                if (!this.connected) {

                    this.connected = true;

                    this.lastSave = now;
                    this.lastEdit = now;
                }

                if (now < this.retryAfter)
                    return;

                var p = app.project;

                if (!p || !p.file) {

                    this.path = "";
                    return;
                }

                // Рендер имеет приоритет.

                if (this.renderBlocked(p))
                    return;

                if (!this.readSettings())
                    return;

                if (!this.enabled)
                    return;

                if (!/\.aep$/i.test(p.file.name))
                    return;

                var currentFolder =
                    decodedName(p.file.parent)
                    .toLowerCase();

                if (currentFolder === "aeautosave backups" ||
                    currentFolder === "backups")
                    return;

                if (this.handleOrganizeRequest(p))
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

                if (p.dirty !== true)
                    return;

                if (now - this.lastSave < this.interval)
                    return;

                if (this.smartMode &&
                    now - this.lastEdit < this.idleDelay)
                    return;

                this.save(p);

            } catch (e) {

                this.log(
                    "ERROR",
                    e.toString()
                );

                this.retryAfter =
                    timestamp() + 60000;

            } finally {

                this.busy = false;
            }
        }
    };

    g.AEAutoSave.task = app.scheduleTask(
        "$.global.AEAutoSave.check()",
        1000,
        true
    );

})();