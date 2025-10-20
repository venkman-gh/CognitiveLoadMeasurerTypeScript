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
}

export interface ExperimentWithCounts extends Experiment {
    taskCount: number;
    participantCount: number;
}

export interface ExperimentWithResearcher extends ExperimentWithCounts {
    researcher: {
        id: string;
        firstName: string;
        lastName: string;
        email: string;
        institution?: string;
    };
}