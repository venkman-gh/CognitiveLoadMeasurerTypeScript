import { Experiment } from './experiment';

export interface Participant {
    id: string;
    name: string;
    createdAt: string;
    updateAt: string;
    experimentCount?: number;
    taskCount?: number;
    experiments?: Experiment[];
}