import { 
  Researcher, 
  Experiment, 
  Task, 
  ShapeImage, 
  ExperimentTask, 
  TaskConfigurationShapeImage,
  ExperimentWithDetails,
  TaskWithShapes
} from '@/types';

// Mock researchers
export const mockResearchers: Researcher[] = [
  {
    id: "fb7660de-de1b-425e-b3e5-60380e5929ef",
    firstName: "Frits",
    lastName: "Spits",
    createdAt: "2025-09-05T12:38:57.526Z",
    updatedAt: "2025-01-01T00:00:00.000Z"
  },
  {
    id: "ec42af9a-df58-46e1-8006-c89d55345227",
    firstName: "Jane",
    lastName: "Smith",
    createdAt: "2025-10-02T06:43:48.419Z",
    updatedAt: "2025-01-01T00:00:00.000Z"
  },
  {
    id: "a1b2c3d4-e5f6-4789-1234-567890abcdef",
    firstName: "John",
    lastName: "Doe",
    createdAt: "2025-09-15T10:30:00.000Z",
    updatedAt: "2025-01-01T00:00:00.000Z"
  }
];

// Mock shape images (using the actual SVG data from the DB)
export const mockShapeImages: ShapeImage[] = [
  {
    id: "f5bacee2-c25d-4a06-ac6c-7524c2b712e7",
    filename: "Volume 3D 25 percent",
    fileExtension: ".svg",
    data: "PHN2ZyB3aWR0aD0iNDAwIiBoZWlnaHQ9IjI1MCIgeG1sbnM9Imh0dHA6Ly93d3cudzMub3JnLzIwMDAvc3ZnIj4KICA8ZyB0cmFuc2Zvcm09InRyYW5zbGF0ZSgxNDMuNzUsOTMuNzUpIHNjYWxlKDAuMjUpIj4KICAgIDwhLS0gVG9wIGZhY2UgKGxpZ2h0ZXN0KSAtLT4KICAgIDxwb2x5Z29uIHBvaW50cz0iMTAwLDEwMCAzMDAsMTAwIDM1MCw1MCAxNTAsNTAiIGZpbGw9IiNmZmNjY2MiIHN0cm9rZT0iYmxhY2siIHN0cm9rZS13aWR0aD0iMSIvPgogICAgPCEtLSBSaWdodCBmYWNlIChsaWdodGVyIHRoYW4gZnJvbnQgYnV0IGRhcmtlciB0aGFuIHRvcCkgLS0+CiAgICA8cG9seWdvbiBwb2ludHM9IjMwMCwyMDAgMzAwLDEwMCAzNTAsNTAgMzUwLDE1MCIgZmlsbD0iI2ZmOTk5OSIgc3Ryb2tlPSJibGFjayIgc3Ryb2tlLXdpZHRoPSIxIi8+CiAgICA8IS0tIEZyb250IGZhY2UgKGRhcmtlc3QpIC0tPgogICAgPHBvbHlnb24gcG9pbnRzPSIxMDAsMjAwIDMwMCwyMDAgMzAwLDEwMCAxMDAsMTAwIiBmaWxsPSIjOTkwMDAwIiBzdHJva2U9ImJsYWNrIiBzdHJva2Utd2lkdGg9IjEiLz4KICA8L2c+Cjwvc3ZnPg==",
    createdAt: "2025-09-05T12:36:11.452Z",
    updatedAt: "2025-09-05T12:44:07.106Z"
  },
  {
    id: "077f53f5-48a5-4204-9d9b-1df5e9e14535",
    filename: "Volume 3D 25 percent 2",
    fileExtension: ".svg",
    data: "PHN2ZyB3aWR0aD0iNDAwIiBoZWlnaHQ9IjI1MCIgeG1sbnM9Imh0dHA6Ly93d3cudzMub3JnLzIwMDAvc3ZnIj4KICA8ZyB0cmFuc2Zvcm09InRyYW5zbGF0ZSgxNDMuNzUsOTMuNzUpIHNjYWxlKDAuMjUpIj4KICAgIDwhLS0gVG9wIGZhY2UgKGxpZ2h0ZXN0KSAtLT4KICAgIDxwb2x5Z29uIHBvaW50cz0iMTAwLDEwMCAzMDAsMTAwIDM1MCw1MCAxNTAsNTAiIGZpbGw9IiNmZmNjY2MiIHN0cm9rZT0iYmxhY2siIHN0cm9rZS13aWR0aD0iMSIvPgogICAgPCEtLSBSaWdodCBmYWNlIChsaWdodGVyIHRoYW4gZnJvbnQgYnV0IGRhcmtlciB0aGFuIHRvcCkgLS0+CiAgICA8cG9seWdvbiBwb2ludHM9IjMwMCwyMDAgMzAwLDEwMCAzNTAsNTAgMzUwLDE1MCIgZmlsbD0iI2ZmOTk5OSIgc3Ryb2tlPSJibGFjayIgc3Ryb2tlLXdpZHRoPSIxIi8+CiAgICA8IS0tIEZyb250IGZhY2UgKGRhcmtlc3QpIC0tPgogICAgPHBvbHlnb24gcG9pbnRzPSIxMDAsMjAwIDMwMCwyMDAgMzAwLDEwMCAxMDAsMTAwIiBmaWxsPSIjOTkwMDAwIiBzdHJva2U9ImJsYWNrIiBzdHJva2Utd2lkdGg9IjEiLz4KICA8L2c+Cjwvc3ZnPg==",
    createdAt: "2025-09-05T12:36:11.445Z",
    updatedAt: "2025-09-05T12:44:07.102Z"
  },
  {
    id: "fe7cdb27-742e-4778-bf52-2794aacf73c3",
    filename: "Volume 3D 50 percent",
    fileExtension: ".svg",
    data: "PHN2ZyB3aWR0aD0iNDAwIiBoZWlnaHQ9IjI1MCIgeG1sbnM9Imh0dHA6Ly93d3cudzMub3JnLzIwMDAvc3ZnIj4KICA8ZyB0cmFuc2Zvcm09InRyYW5zbGF0ZSg4Ny41LDYyLjUpIHNjYWxlKDAuNSkiPgogICAgPCEtLSBUb3AgZmFjZSAobGlnaHRlc3QpIC0tPgogICAgPHBvbHlnb24gcG9pbnRzPSIxMDAsMTAwIDMwMCwxMDAgMzUwLDUwIDE1MCw1MCIgZmlsbD0iI2ZmY2NjYyIgc3Ryb2tlPSJibGFjayIgc3Ryb2tlLXdpZHRoPSIxIi8+CiAgICA8IS0tIFJpZ2h0IGZhY2UgKGxpZ2h0ZXIgdGhhbiBmcm9udCBidXQgZGFya2VyIHRoYW4gdG9wKSAtLT4KICAgIDxwb2x5Z29uIHBvaW50cz0iMzAwLDIwMCAzMDAsMTAwIDM1MCw1MCAzNTAsMTUwIiBmaWxsPSIjZmY5OTk5IiBzdHJva2U9ImJsYWNrIiBzdHJva2Utd2lkdGg9IjEiLz4KICAgIDwhLS0gRnJvbnQgZmFjZSAoZGFya2VzdCkgLS0+CiAgICA8cG9seWdvbiBwb2ludHM9IjEwMCwyMDAgMzAwLDIwMCAzMDAsMTAwIDEwMCwxMDAiIGZpbGw9IiM5OTAwMDAiIHN0cm9rZT0iYmxhY2siIHN0cm9rZS13aWR0aD0iMSIvPgogIDwvZz4KPC9zdmc+",
    createdAt: "2025-09-05T12:36:11.492Z",
    updatedAt: "2025-09-05T12:42:29.442Z"
  },
  {
    id: "43268347-44ea-4bb7-9132-9cf379968f71",
    filename: "Red cross",
    fileExtension: ".svg",
    data: "PHN2ZyB3aWR0aD0iMTAwIiBoZWlnaHQ9IjEwMCIgeG1sbnM9Imh0dHA6Ly93d3cudzMub3JnLzIwMDAvc3ZnIj4NICA8cmVjdCB4PSI0MCIgeT0iMTAiIHdpZHRoPSIyMCIgaGVpZ2h0PSI4MCIgZmlsbD0icmVkIiAvPg0gIDxyZWN0IHg9IjEwIiB5PSI0MCIgd2lkdGg9IjgwIiBoZWlnaHQ9IjIwIiBmaWxsPSJyZWQiIC8+DTwvc3ZnPg==",
    createdAt: "2025-09-05T12:36:11.423Z",
    updatedAt: "2025-01-01T00:00:00.000Z"
  }
];

// Mock tasks
export const mockTasks: Task[] = [
  {
    id: "5c53f2a6-bc30-4bcf-b77d-85fd60ca218d",
    nr: 1,
    description: "Find the smallest 3D cube",
    hexBackgroundColor: "#A976A9",
    rows: 20,
    columns: 30,
    solutionRow: 2,
    solutionColumn: 24,
    gridComplexityBaselineSize: 100,
    munznerRankingCsv: "Volume",
    solutionShapeImageId: "f5bacee2-c25d-4a06-ac6c-7524c2b712e7",
    enableAnimation: false,
    complexityScore: 2.9,
    createdAt: "2025-09-05T12:42:29.553Z",
    updatedAt: "2025-09-05T13:05:45.975Z"
  },
  {
    id: "17182406-54a5-4a60-bfe7-cc0fdf8642a0",
    nr: 2,
    description: "Find the 3D image that rotates counter-clockwise",
    hexBackgroundColor: "#D3D3D3",
    rows: 10,
    columns: 10,
    solutionRow: 9,
    solutionColumn: 9,
    gridComplexityBaselineSize: 100,
    munznerRankingCsv: "Motion",
    solutionShapeImageId: "077f53f5-48a5-4204-9d9b-1df5e9e14535",
    enableAnimation: true,
    complexityScore: 0.8,
    createdAt: "2025-09-05T12:44:07.118Z",
    updatedAt: "2025-09-05T13:05:45.977Z"
  }
];

// Mock experiments
export const mockExperiments: Experiment[] = [
  {
    id: "d1faf1a8-2d2b-4864-b68f-e95642fd7ef9",
    title: "3D Shapes Recognition Study",
    description: "In this experiment you will be presented with 3D shapes",
    debriefingDescription: "Thank you for participating!",
    createdBy: "fb7660de-de1b-425e-b3e5-60380e5929ef",
    isCompleted: false,
    randomizeTasks: false,
    gridComplexityBaselineSize: 100,
    createdAt: "2025-09-05T12:39:42.041Z",
    updatedAt: "2025-09-05T12:46:46.065Z",
    participantCount: 15,
    taskCount: 2,
    gridComplexityScore: 2.9
  },
  {
    id: "04b6f12e-e3d2-4fe0-b636-6830e29c734f",
    title: "Cognitive Load Test",
    description: "Testing cognitive load with various visual stimuli",
    debriefingDescription: "Study completed successfully",
    createdBy: "ec42af9a-df58-46e1-8006-c89d55345227",
    isCompleted: true,
    randomizeTasks: true,
    gridComplexityBaselineSize: 100,
    createdAt: "2025-10-02T06:45:03.604Z",
    updatedAt: "2025-10-02T06:45:08.951Z",
    participantCount: 8,
    taskCount: 1,
    gridComplexityScore: 0.8
  }
];

// Mock task configuration shape images
export const mockTaskConfigurationShapeImages: TaskConfigurationShapeImage[] = [
  {
    id: "7b1ef48e-943f-4e84-b9ba-8e7d6cff5865",
    taskConfigurationId: "5c53f2a6-bc30-4bcf-b77d-85fd60ca218d",
    shapeImageId: "f5bacee2-c25d-4a06-ac6c-7524c2b712e7",
    rotationSpeed: 0.0,
    rotateClockwise: true,
    useOrbit: false,
    createdAt: "2025-09-05T12:42:29.588Z",
    updatedAt: "2025-01-01T00:00:00.000Z"
  },
  {
    id: "4eb9b75a-ce18-44b3-b21f-fed4a5e365ba",
    taskConfigurationId: "5c53f2a6-bc30-4bcf-b77d-85fd60ca218d",
    shapeImageId: "fe7cdb27-742e-4778-bf52-2794aacf73c3",
    rotationSpeed: 0.0,
    rotateClockwise: true,
    useOrbit: false,
    createdAt: "2025-09-05T12:42:29.590Z",
    updatedAt: "2025-01-01T00:00:00.000Z"
  },
  {
    id: "bfe0ecd3-7f95-4045-917e-ae0de9b21935",
    taskConfigurationId: "17182406-54a5-4a60-bfe7-cc0fdf8642a0",
    shapeImageId: "077f53f5-48a5-4204-9d9b-1df5e9e14535",
    rotationSpeed: 4.1,
    rotateClockwise: false,
    useOrbit: false,
    createdAt: "2025-09-05T12:44:07.134Z",
    updatedAt: "2025-01-01T00:00:00.000Z"
  },
  {
    id: "a80feb0c-db45-4934-b6d0-80638db37889",
    taskConfigurationId: "17182406-54a5-4a60-bfe7-cc0fdf8642a0",
    shapeImageId: "f5bacee2-c25d-4a06-ac6c-7524c2b712e7",
    rotationSpeed: 4.6,
    rotateClockwise: true,
    useOrbit: false,
    createdAt: "2025-09-05T12:44:07.137Z",
    updatedAt: "2025-01-01T00:00:00.000Z"
  }
];

// Helper functions to get related data
export function getResearcherById(id: string): Researcher | undefined {
  return mockResearchers.find(r => r.id === id);
}

export function getShapeImageById(id: string): ShapeImage | undefined {
  return mockShapeImages.find(s => s.id === id);
}

export function getTaskConfigurationShapeImages(taskId: string): (TaskConfigurationShapeImage & { shapeImage: ShapeImage })[] {
  return mockTaskConfigurationShapeImages
    .filter(tcsi => tcsi.taskConfigurationId === taskId)
    .map(tcsi => ({
      ...tcsi,
      shapeImage: getShapeImageById(tcsi.shapeImageId)!
    }))
    .filter(item => item.shapeImage);
}

export function getTaskWithShapes(taskId: string): TaskWithShapes | undefined {
  const task = mockTasks.find(t => t.id === taskId);
  if (!task) return undefined;

  const shapes = getTaskConfigurationShapeImages(taskId);
  const solutionShape = getShapeImageById(task.solutionShapeImageId);

  return {
    ...task,
    shapes,
    solutionShape
  };
}

export function getExperimentWithDetails(experimentId: string): ExperimentWithDetails | undefined {
  const experiment = mockExperiments.find(e => e.id === experimentId);
  if (!experiment) return undefined;

  const researcher = getResearcherById(experiment.createdBy);
  if (!researcher) return undefined;

  // Get tasks for this experiment (simplified - in real app would use ExperimentTasks table)
  const tasks = mockTasks.map(task => getTaskWithShapes(task.id)!).filter(Boolean);

  return {
    ...experiment,
    researcher,
    tasks
  };
}