import { app, BrowserWindow } from "electron";
import serve from "electron-serve";
import path from "path";

const loadURL = serve({ directory: "out" });

const createWindow = async () => {
    const win = new BrowserWindow({
        width: 1200,
        height: 800,
        webPreferences: {
            nodeIntegration: false,
            contextIsolation: true,
        },
    });

    win.maximize();
    win.removeMenu();

    const isDev = !app.isPackaged;

    if (isDev) {
        await win.loadURL("http://localhost:4000");
    } else {
        await loadURL(win);
    }


};

app.whenReady().then(createWindow);

app.on("window-all-closed", () => {
    if (process.platform !== "darwin") app.quit();
});