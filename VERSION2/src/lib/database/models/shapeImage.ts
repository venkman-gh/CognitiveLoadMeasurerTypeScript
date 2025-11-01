export interface ShapeImage {
    id: string;
    fileName: string;
    fileExtension: string;
    data: string; // Base64 encoded string
    createdAt: string;
    updateAt: string;

    // Optional fields populated in different contexts
    taskCount?: number;
    configurationCount?: number;
    fileSize?: number;

    // Animation properties (populated when fetched as part of task configuration)
    rotationSpeed?: number;
    rotateClockwise?: number; // SQLite uses integer for boolean
    useOrbit?: number; // SQLite uses integer for boolean
}