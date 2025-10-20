export interface Researcher {
    id: string;
    firstName: string;
    lastName: string;
    createdAt: string;
    updateAt: string;
}

export interface ResearcherWithCounts extends Researcher {
    experimentCount: number;
}

export interface ResearcherSummary {
    id: string;
    fullName: string;
    firstName: string;
    lastName: string;
    experimentCount: number;
    completedExperiments: number;
    activeExperiments: number;
}