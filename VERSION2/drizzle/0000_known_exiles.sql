-- Current sql file was generated after introspecting the database
-- If you want to run this migration please uncomment this code before executing migrations
/*
CREATE TABLE `Participants` (
	`Id` text PRIMARY KEY NOT NULL,
	`Name` text NOT NULL,
	`CreatedAt` text NOT NULL,
	`UpdateAt` text NOT NULL
);
--> statement-breakpoint
CREATE TABLE `Researchers` (
	`Id` text PRIMARY KEY NOT NULL,
	`FirstName` text NOT NULL,
	`LastName` text NOT NULL,
	`CreatedAt` text NOT NULL,
	`UpdateAt` text NOT NULL
);
--> statement-breakpoint
CREATE TABLE `ShapeImages` (
	`Id` text PRIMARY KEY NOT NULL,
	`FileName` text NOT NULL,
	`FileExtension` text NOT NULL,
	`Data` blob NOT NULL,
	`CreatedAt` text NOT NULL,
	`UpdateAt` text NOT NULL
);
--> statement-breakpoint
CREATE TABLE `Visualizations` (
	`Id` text PRIMARY KEY NOT NULL,
	`Name` text NOT NULL,
	`Description` text NOT NULL,
	`VisualizationType` integer NOT NULL,
	`CreatedAt` text NOT NULL,
	`UpdateAt` text NOT NULL
);
--> statement-breakpoint
CREATE TABLE `Experiments` (
	`Id` text PRIMARY KEY NOT NULL,
	`Title` text NOT NULL,
	`Description` text,
	`DebriefingDescription` text,
	`CreatedBy` text NOT NULL,
	`IsCompleted` integer NOT NULL,
	`RandomizeTasks` integer NOT NULL,
	`GridComplexityBaselineSize` integer NOT NULL,
	`CreatedAt` text NOT NULL,
	`UpdateAt` text NOT NULL,
	FOREIGN KEY (`CreatedBy`) REFERENCES `Researchers`(`Id`) ON UPDATE no action ON DELETE cascade
);
--> statement-breakpoint
CREATE INDEX `IX_Experiments_CreatedBy` ON `Experiments` (`CreatedBy`);--> statement-breakpoint
CREATE TABLE `Tasks` (
	`Id` text PRIMARY KEY NOT NULL,
	`Nr` text NOT NULL,
	`Description` text NOT NULL,
	`HexBackgroundColor` text NOT NULL,
	`Rows` integer NOT NULL,
	`Columns` integer NOT NULL,
	`SolutionRow` integer NOT NULL,
	`SolutionColumn` integer NOT NULL,
	`GridComplexityBaselineSize` integer NOT NULL,
	`MunznerRankingCsv` text NOT NULL,
	`SolutionShapeImageId` text NOT NULL,
	`EnableAnimation` integer NOT NULL,
	`ComplexityScore` real NOT NULL,
	`CreatedAt` text NOT NULL,
	`UpdateAt` text NOT NULL,
	FOREIGN KEY (`SolutionShapeImageId`) REFERENCES `ShapeImages`(`Id`) ON UPDATE no action ON DELETE restrict
);
--> statement-breakpoint
CREATE INDEX `IX_Tasks_SolutionShapeImageId` ON `Tasks` (`SolutionShapeImageId`);--> statement-breakpoint
CREATE TABLE `ParticipantExperiments` (
	`Id` text PRIMARY KEY NOT NULL,
	`ParticipantId` text NOT NULL,
	`ExperimentId` text NOT NULL,
	`CreatedAt` text NOT NULL,
	`UpdateAt` text NOT NULL,
	FOREIGN KEY (`ParticipantId`) REFERENCES `Participants`(`Id`) ON UPDATE no action ON DELETE cascade,
	FOREIGN KEY (`ExperimentId`) REFERENCES `Experiments`(`Id`) ON UPDATE no action ON DELETE cascade
);
--> statement-breakpoint
CREATE UNIQUE INDEX `IX_ParticipantExperiments_ParticipantId` ON `ParticipantExperiments` (`ParticipantId`);--> statement-breakpoint
CREATE INDEX `IX_ParticipantExperiments_ExperimentId` ON `ParticipantExperiments` (`ExperimentId`);--> statement-breakpoint
CREATE TABLE `ExperimentTasks` (
	`Id` text PRIMARY KEY NOT NULL,
	`ExperimentId` text NOT NULL,
	`TaskConfigurationId` text NOT NULL,
	`CreatedAt` text NOT NULL,
	`UpdateAt` text NOT NULL,
	FOREIGN KEY (`TaskConfigurationId`) REFERENCES `Tasks`(`Id`) ON UPDATE no action ON DELETE cascade,
	FOREIGN KEY (`ExperimentId`) REFERENCES `Experiments`(`Id`) ON UPDATE no action ON DELETE cascade
);
--> statement-breakpoint
CREATE INDEX `IX_ExperimentTasks_TaskConfigurationId` ON `ExperimentTasks` (`TaskConfigurationId`);--> statement-breakpoint
CREATE INDEX `IX_ExperimentTasks_ExperimentId` ON `ExperimentTasks` (`ExperimentId`);--> statement-breakpoint
CREATE TABLE `TaskConfigurationShapeImages` (
	`Id` text PRIMARY KEY NOT NULL,
	`TaskConfigurationId` text NOT NULL,
	`ShapeImageId` text NOT NULL,
	`RotationSpeed` real NOT NULL,
	`RotateClockwise` integer NOT NULL,
	`UseOrbit` integer NOT NULL,
	`CreatedAt` text NOT NULL,
	`UpdateAt` text NOT NULL,
	FOREIGN KEY (`TaskConfigurationId`) REFERENCES `Tasks`(`Id`) ON UPDATE no action ON DELETE cascade,
	FOREIGN KEY (`ShapeImageId`) REFERENCES `ShapeImages`(`Id`) ON UPDATE no action ON DELETE cascade
);
--> statement-breakpoint
CREATE INDEX `IX_TaskConfigurationShapeImages_TaskConfigurationId` ON `TaskConfigurationShapeImages` (`TaskConfigurationId`);--> statement-breakpoint
CREATE INDEX `IX_TaskConfigurationShapeImages_ShapeImageId` ON `TaskConfigurationShapeImages` (`ShapeImageId`);--> statement-breakpoint
CREATE TABLE `ParticipantTasks` (
	`Id` text PRIMARY KEY NOT NULL,
	`WindowWidth` real NOT NULL,
	`WindowHeight` real NOT NULL,
	`DateTime` text NOT NULL,
	`Duration` text NOT NULL,
	`NrOfClicks` integer NOT NULL,
	`ParticipantId` text NOT NULL,
	`ParticipantExperimentId` text NOT NULL,
	`TaskConfigurationId` text NOT NULL,
	`ParticipantTaskRecordedDataId` text NOT NULL,
	`CreatedAt` text NOT NULL,
	`UpdateAt` text NOT NULL,
	FOREIGN KEY (`TaskConfigurationId`) REFERENCES `Tasks`(`Id`) ON UPDATE no action ON DELETE cascade,
	FOREIGN KEY (`ParticipantExperimentId`) REFERENCES `ParticipantExperiments`(`Id`) ON UPDATE no action ON DELETE cascade
);
--> statement-breakpoint
CREATE INDEX `IX_ParticipantTasks_TaskConfigurationId` ON `ParticipantTasks` (`TaskConfigurationId`);--> statement-breakpoint
CREATE INDEX `IX_ParticipantTasks_ParticipantExperimentId` ON `ParticipantTasks` (`ParticipantExperimentId`);--> statement-breakpoint
CREATE TABLE `ParticipantTaskRecordedDatasets` (
	`Id` text PRIMARY KEY NOT NULL,
	`ParticipantTaskId` text NOT NULL,
	`GazeDataFilePath` text NOT NULL,
	`ScreenshotFilePath` text NOT NULL,
	`GazeToolkitOutputFilePath` text NOT NULL,
	`EmotivCortexOutputFolderPath` text NOT NULL,
	`EmotivStreamsSelected` text NOT NULL,
	`RecordedAt` text NOT NULL,
	`CreatedAt` text NOT NULL,
	`UpdateAt` text NOT NULL,
	FOREIGN KEY (`ParticipantTaskId`) REFERENCES `ParticipantTasks`(`Id`) ON UPDATE no action ON DELETE cascade
);
--> statement-breakpoint
CREATE UNIQUE INDEX `IX_ParticipantTaskRecordedDatasets_ParticipantTaskId` ON `ParticipantTaskRecordedDatasets` (`ParticipantTaskId`);
*/