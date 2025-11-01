import { Researcher } from "./researcher";

export interface Experiment {
    id: string;
    title: string;
    description: string | null;
    debriefingDescription: string | null;
    createdBy: string;  // Foreign key to researcher id
    isCompleted: number;
    randomizeTasks: number;
    gridComplexityBaselineSize: number;
    createdAt: string;
    updatedAt?: string;
    taskCount?: number;
    participantCount?: number;
    researcher?: Researcher;
}