import { ShapeImage } from "./shapeImage";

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

// export interface TaskWithCounts extends Task {
//     experimentCount: number;
//     participantCount: number;
//     shapeImageCount: number;
// }

export interface TaskConfigurationShape {
    id: string;
    shapeImage: ShapeImage;
    rotationSpeed: number;
    rotateClockwise: number; // SQLite uses integer for boolean
    useOrbit: number; // SQLite uses integer for boolean
}

export interface TaskWithShapes extends Task {
    defaultShape: ShapeImage;
    solutionShape: ShapeImage;
    shapes: TaskConfigurationShape[]; // All non-solution shapes with animation settings
}

// export interface TaskWithDetails extends TaskWithCounts {
//     shapeImage: {
//         id: string;
//         fileName: string;
//         fileExtension: string;
//     };
//     experiments: {
//         id: string;
//         title: string;
//     }[];
// }