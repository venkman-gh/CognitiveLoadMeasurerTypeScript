import { BetterSQLite3Database, drizzle } from 'drizzle-orm/better-sqlite3';
import Database from 'better-sqlite3';

import { getDatabasePath } from '@/lib/utils/db';

const dbPath = getDatabasePath();

const sqlite = new Database(dbPath);
export const db: BetterSQLite3Database = drizzle(sqlite);

