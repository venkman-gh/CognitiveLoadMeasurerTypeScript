export interface Task {
    id: string;
    nr: string;
    description: string;
    hexBackgroundColor: string;
    rows: number;
    columns: number;
    solutionRow: number;
    solutionColumn: number;
    gridComplexityBaselineSize: number;
    munznerRankingCsv: string;
    solutionShapeImageId: string;
    enableAnimation: number;
    complexityScore: number;
    createdAt: string;
    updateAt: string;
}

export interface TaskWithCounts extends Task {
    experimentCount: number;
    participantCount: number;
    shapeImageCount: number;
}

export interface TaskWithShapeImage extends Task {
    shapeImage: {
        id: string;
        fileName: string;
        fileExtension: string;
    };
}

export interface TaskWithDetails extends TaskWithCounts {
    shapeImage: {
        id: string;
        fileName: string;
        fileExtension: string;
    };
    experiments: {
        id: string;
        title: string;
    }[];
}

export interface TaskSummary {
    id: string;
    nr: string;
    description: string;
    complexityScore: number;
    experimentCount: number;
    averagePerformance?: number;
}