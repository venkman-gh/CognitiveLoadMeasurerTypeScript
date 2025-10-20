// Core data models based on the database structure

export interface Researcher {
  id: string;
  firstName: string;
  lastName: string;
  createdAt: string;
  updatedAt: string;
}

export interface Experiment {
  id: string;
  title: string;
  description: string;
  debriefingDescription: string;
  createdBy: string; // Researcher ID
  isCompleted: boolean;
  randomizeTasks: boolean;
  gridComplexityBaselineSize: number;
  createdAt: string;
  updatedAt: string;
  // Computed fields
  participantCount?: number;
  taskCount?: number;
  gridComplexityScore?: number;
}

export interface Task {
  id: string;
  nr: number;
  description: string;
  hexBackgroundColor: string;
  rows: number;
  columns: number;
  solutionRow: number;
  solutionColumn: number;
  gridComplexityBaselineSize: number;
  munznerRankingCsv: string;
  solutionShapeImageId: string;
  enableAnimation: boolean;
  complexityScore: number;
  createdAt: string;
  updatedAt: string;
}

export interface ShapeImage {
  id: string;
  fileName: string;
  fileExtension: string;
  data: string; // Base64 encoded SVG data
  createdAt: string;
  updatedAt: string;
}

export interface ExperimentTask {
  id: string;
  experimentId: string;
  taskConfigurationId: string;
  createdAt: string;
  updatedAt: string;
}

export interface TaskConfigurationShapeImage {
  id: string;
  taskConfigurationId: string;
  shapeImageId: string;
  rotationSpeed: number;
  rotateClockwise: boolean;
  useOrbit: boolean;
  createdAt: string;
  updatedAt: string;
}

// UI-specific types
export interface TaskWithShapes extends Task {
  shapes: (TaskConfigurationShapeImage & { shapeImage: ShapeImage })[];
  solutionShape?: ShapeImage;
}

export interface ExperimentWithDetails extends Experiment {
  researcher: Researcher;
  tasks: TaskWithShapes[];
}

// Form types for creating/editing
export interface CreateResearcherForm {
  firstName: string;
  lastName: string;
}

export interface CreateExperimentForm {
  title: string;
  description: string;
  debriefingDescription: string;
  randomizeTasks: boolean;
}

export interface CreateTaskForm {
  description: string;
  hexBackgroundColor: string;
  rows: number;
  columns: number;
  munznerRanking: string;
  enableAnimation: boolean;
  rotationSpeed?: number;
  rotateClockwise?: boolean;
  selectedShapes: string[]; // ShapeImage IDs
  solutionShapeId: string;
}

export interface CreateShapeForm {
  filename: string;
  svgData: string;
}

// Munzner ranking options (based on visual encoding effectiveness)
export const MUNZNER_RANKINGS = [
  "Position",
  "Length", 
  "Angle",
  "Slope",
  "Area",
  "Volume",
  "Density",
  "Color Saturation",
  "Color Hue",
  "Texture",
  "Connection",
  "Containment",
  "Motion"
] as const;

export type MunznerRanking = typeof MUNZNER_RANKINGS[number];

// Grid complexity calculation helpers
export interface GridComplexity {
  rows: number;
  columns: number;
  score: number;
}

// Animation settings
export interface AnimationSettings {
  enabled: boolean;
  rotationSpeed: number;
  clockwise: boolean;
  useOrbit: boolean;
}