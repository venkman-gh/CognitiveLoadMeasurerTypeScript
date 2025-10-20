import { defineConfig } from 'drizzle-kit';
import { getDatabasePath } from '@/lib/utils/db'

export default defineConfig({
    out: './drizzle',
    schema: './src/db/schema.ts',
    dialect: 'sqlite',
    dbCredentials: {
        url: `file:${getDatabasePath()}`,
    },
});