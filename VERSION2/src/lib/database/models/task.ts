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
    solutionShapeImageId: string; // ID used to identify solution shape and exclude from random picks
    enableAnimation: number;
    complexityScore: number;
    createdAt: string;
    updateAt: string;

    // Populated by repository - ALL shapes including the solution
    shapes: ShapeImage[]; // All configured shapes with animation properties (including solution)
}