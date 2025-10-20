import { sqliteTable, text, blob, integer, index, real, uniqueIndex } from "drizzle-orm/sqlite-core"

export const participants = sqliteTable("Participants", {
	id: text("Id").primaryKey().notNull(),
	name: text("Name").notNull(),
	createdAt: text("CreatedAt").notNull(),
	updateAt: text("UpdateAt").notNull(),
});

export const researchers = sqliteTable("Researchers", {
	id: text("Id").primaryKey().notNull(),
	firstName: text("FirstName").notNull(),
	lastName: text("LastName").notNull(),
	createdAt: text("CreatedAt").notNull(),
	updateAt: text("UpdateAt").notNull(),
});

export const shapeImages = sqliteTable("ShapeImages", {
	id: text("Id").primaryKey().notNull(),
	fileName: text("FileName").notNull(),
	fileExtension: text("FileExtension").notNull(),
	data: blob("Data").notNull(),
	createdAt: text("CreatedAt").notNull(),
	updateAt: text("UpdateAt").notNull(),
});

export const visualizations = sqliteTable("Visualizations", {
	id: text("Id").primaryKey().notNull(),
	name: text("Name").notNull(),
	description: text("Description").notNull(),
	visualizationType: integer("VisualizationType").notNull(),
	createdAt: text("CreatedAt").notNull(),
	updateAt: text("UpdateAt").notNull(),
});

export const experiments = sqliteTable("Experiments", {
	id: text("Id").primaryKey().notNull(),
	title: text("Title").notNull(),
	description: text("Description"),
	debriefingDescription: text("DebriefingDescription"),
	createdBy: text("CreatedBy").notNull().references(() => researchers.id, { onDelete: "cascade" }),
	isCompleted: integer("IsCompleted").notNull(),
	randomizeTasks: integer("RandomizeTasks").notNull(),
	gridComplexityBaselineSize: integer("GridComplexityBaselineSize").notNull(),
	createdAt: text("CreatedAt").notNull(),
	updateAt: text("UpdateAt").notNull(),
},
	(table) => [
		index("IX_Experiments_CreatedBy").on(table.createdBy),
	]);

export const tasks = sqliteTable("Tasks", {
	id: text("Id").primaryKey().notNull(),
	nr: text("Nr").notNull(),
	description: text("Description").notNull(),
	hexBackgroundColor: text("HexBackgroundColor").notNull(),
	rows: integer("Rows").notNull(),
	columns: integer("Columns").notNull(),
	solutionRow: integer("SolutionRow").notNull(),
	solutionColumn: integer("SolutionColumn").notNull(),
	gridComplexityBaselineSize: integer("GridComplexityBaselineSize").notNull(),
	munznerRankingCsv: text("MunznerRankingCsv").notNull(),
	solutionShapeImageId: text("SolutionShapeImageId").notNull().references(() => shapeImages.id, { onDelete: "restrict" }),
	enableAnimation: integer("EnableAnimation").notNull(),
	complexityScore: real("ComplexityScore").notNull(),
	createdAt: text("CreatedAt").notNull(),
	updateAt: text("UpdateAt").notNull(),
},
	(table) => [
		index("IX_Tasks_SolutionShapeImageId").on(table.solutionShapeImageId),
	]);

export const participantExperiments = sqliteTable("ParticipantExperiments", {
	id: text("Id").primaryKey().notNull(),
	participantId: text("ParticipantId").notNull().references(() => participants.id, { onDelete: "cascade" }),
	experimentId: text("ExperimentId").notNull().references(() => experiments.id, { onDelete: "cascade" }),
	createdAt: text("CreatedAt").notNull(),
	updateAt: text("UpdateAt").notNull(),
},
	(table) => [
		uniqueIndex("IX_ParticipantExperiments_ParticipantId").on(table.participantId),
		index("IX_ParticipantExperiments_ExperimentId").on(table.experimentId),
	]);

export const experimentTasks = sqliteTable("ExperimentTasks", {
	id: text("Id").primaryKey().notNull(),
	experimentId: text("ExperimentId").notNull().references(() => experiments.id, { onDelete: "cascade" }),
	taskConfigurationId: text("TaskConfigurationId").notNull().references(() => tasks.id, { onDelete: "cascade" }),
	createdAt: text("CreatedAt").notNull(),
	updateAt: text("UpdateAt").notNull(),
},
	(table) => [
		index("IX_ExperimentTasks_TaskConfigurationId").on(table.taskConfigurationId),
		index("IX_ExperimentTasks_ExperimentId").on(table.experimentId),
	]);

export const taskConfigurationShapeImages = sqliteTable("TaskConfigurationShapeImages", {
	id: text("Id").primaryKey().notNull(),
	taskConfigurationId: text("TaskConfigurationId").notNull().references(() => tasks.id, { onDelete: "cascade" }),
	shapeImageId: text("ShapeImageId").notNull().references(() => shapeImages.id, { onDelete: "cascade" }),
	rotationSpeed: real("RotationSpeed").notNull(),
	rotateClockwise: integer("RotateClockwise").notNull(),
	useOrbit: integer("UseOrbit").notNull(),
	createdAt: text("CreatedAt").notNull(),
	updateAt: text("UpdateAt").notNull(),
},
	(table) => [
		index("IX_TaskConfigurationShapeImages_TaskConfigurationId").on(table.taskConfigurationId),
		index("IX_TaskConfigurationShapeImages_ShapeImageId").on(table.shapeImageId),
	]);

export const participantTasks = sqliteTable("ParticipantTasks", {
	id: text("Id").primaryKey().notNull(),
	windowWidth: real("WindowWidth").notNull(),
	windowHeight: real("WindowHeight").notNull(),
	dateTime: text("DateTime").notNull(),
	duration: text("Duration").notNull(),
	nrOfClicks: integer("NrOfClicks").notNull(),
	participantId: text("ParticipantId").notNull(),
	participantExperimentId: text("ParticipantExperimentId").notNull().references(() => participantExperiments.id, { onDelete: "cascade" }),
	taskConfigurationId: text("TaskConfigurationId").notNull().references(() => tasks.id, { onDelete: "cascade" }),
	participantTaskRecordedDataId: text("ParticipantTaskRecordedDataId").notNull(),
	createdAt: text("CreatedAt").notNull(),
	updateAt: text("UpdateAt").notNull(),
},
	(table) => [
		index("IX_ParticipantTasks_TaskConfigurationId").on(table.taskConfigurationId),
		index("IX_ParticipantTasks_ParticipantExperimentId").on(table.participantExperimentId),
	]);

export const participantTaskRecordedDatasets = sqliteTable("ParticipantTaskRecordedDatasets", {
	id: text("Id").primaryKey().notNull(),
	participantTaskId: text("ParticipantTaskId").notNull().references(() => participantTasks.id, { onDelete: "cascade" }),
	gazeDataFilePath: text("GazeDataFilePath").notNull(),
	screenshotFilePath: text("ScreenshotFilePath").notNull(),
	gazeToolkitOutputFilePath: text("GazeToolkitOutputFilePath").notNull(),
	emotivCortexOutputFolderPath: text("EmotivCortexOutputFolderPath").notNull(),
	emotivStreamsSelected: text("EmotivStreamsSelected").notNull(),
	recordedAt: text("RecordedAt").notNull(),
	createdAt: text("CreatedAt").notNull(),
	updateAt: text("UpdateAt").notNull(),
},
	(table) => [
		uniqueIndex("IX_ParticipantTaskRecordedDatasets_ParticipantTaskId").on(table.participantTaskId),
	]);

