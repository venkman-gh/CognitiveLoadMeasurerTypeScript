import fs from 'fs';
import path from 'path';
import 'dotenv/config';

interface ElectronWindow extends Window {
    require: (module: string) => unknown;
}

interface ElectronModule {
    remote: {
        app: {
            getPath: (name: string) => string;
            getAppPath: () => string;
        };
    };
}

interface ElectronApp {
    getPath: (name: string) => string;
    getAppPath: () => string;
}

export function getDatabasePath(): string {
    let dbPath: string;
    let templatePath: string;

    // Helper function to safely get Electron app
    const getElectronApp = (): ElectronApp | null => {
        try {
            if (typeof window !== 'undefined') {
                const electronWindow = window as unknown as ElectronWindow;
                if (electronWindow.require) {
                    const electron = electronWindow.require('electron') as ElectronModule;
                    return electron.remote.app;
                }
            } else if (process.versions && process.versions.electron) {
                // Use dynamic import to avoid ESLint error

                const electron = eval('require')('electron') as { app: ElectronApp };
                return electron.app;
            }
        } catch (error) {
            console.warn('Failed to access Electron app:', error);
        }
        return null;
    };

    const electronApp = getElectronApp();

    if (electronApp) {
        dbPath = path.join(electronApp.getPath('userData'), 'clm.db');
        templatePath = path.join(electronApp.getAppPath(), 'resources/template.db');
    } else {
        // Development environment fallback
        const dataDir = path.join(process.cwd(), 'data');
        dbPath = path.join(dataDir, 'clm.db');
        templatePath = path.join(process.cwd(), 'resources', 'template.db');
    }

    if (!fs.existsSync(path.dirname(dbPath))) {
        fs.mkdirSync(path.dirname(dbPath), { recursive: true });
    }

    if (!fs.existsSync(dbPath)) {
        console.log('Database file not found, copying template database to:', dbPath);
        if (fs.existsSync(templatePath)) {
            fs.copyFileSync(templatePath, dbPath);
        } else {
            console.warn('Template database not found at:', templatePath);
            console.log('Creating empty database at:', dbPath);
            // Create empty database file
            fs.writeFileSync(dbPath, '');
        }
    }

    return dbPath;
}