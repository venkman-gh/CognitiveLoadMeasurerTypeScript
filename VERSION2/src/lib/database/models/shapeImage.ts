export interface ShapeImage {
    id: string;
    fileName: string;
    fileExtension: string;
    data: string; // Base64 encoded string
    createdAt: string;
    updateAt: string;
}

export interface ShapeImageWithCounts extends ShapeImage {
    taskCount: number;
    configurationCount: number;
    fileSize: number;
}

export interface ShapeImageSummary {
    id: string;
    fileName: string;
    fileExtension: string;
    fileSize: number;
    taskCount: number;
    usageCount: number;
}