export interface TaskShape {
    id: string;
    shapeImageId: string;
    fileName: string;
    data: string; // Base64 encoded SVG
    rotationSpeed?: number;
    rotateClockwise?: boolean;
    useOrbit?: boolean;
}

export interface TaskFormData {
    // Step 1: General Info
    // nr is auto-generated, not in form
    rows: number;
    columns: number;
    munznerRankingCsv: string;
    description: string;
    hexBackgroundColor: string;
    solutionRow: number;
    solutionColumn: number;

    // Step 2: Shapes
    shapes: TaskShape[];
    solutionShapeId: string;

    // Step 3: Animation (optional)
    enableAnimation: boolean;
}
