# Database Models and Repositories

## Overview

This document provides a comprehensive overview of the database models and repositories built for the Cognitive Load Measurer project. The implementation follows a clean repository pattern with TypeScript interfaces and Drizzle ORM integration.

## Architecture

### Models

Each entity has corresponding TypeScript interfaces that define:

- **Base interface**: Core entity properties
- **Extended interfaces**: Additional computed properties (counts, relationships)
- **Summary interfaces**: Lightweight views for list displays

### Repositories

Each repository provides:

- **CRUD operations**: Create, Read, Update, Delete
- **Relationship queries**: Junction table management
- **Aggregation methods**: Counts and statistics
- **Search functionality**: Find by various criteria

## Entities and Relationships

### Core Entities

1. **Researchers** - Scientists conducting experiments
2. **Experiments** - Research studies with tasks and participants
3. **Participants** - Subjects taking part in experiments
4. **Tasks** - Individual cognitive tasks with complexity scores
5. **ShapeImages** - Visual stimuli used in tasks
6. **ParticipantTasks** - Results of participants completing tasks

### Junction Tables

- **ParticipantExperiments**: Many-to-many between Participants and Experiments
- **ExperimentTasks**: Many-to-many between Experiments and Tasks
- **TaskConfigurationShapeImages**: Many-to-many between Tasks and ShapeImages

## File Structure

```
src/lib/database/
├── models/
│   ├── experiment.ts       # Experiment interfaces
│   ├── researcher.ts       # Researcher interfaces
│   ├── participant.ts      # Participant interfaces
│   ├── task.ts            # Task interfaces
│   ├── shapeImage.ts      # ShapeImage interfaces
│   ├── participantTask.ts # ParticipantTask interfaces
│   └── index.ts           # Model exports
├── repositories/
│   ├── experiments.ts      # Experiment repository
│   ├── researchers.ts      # Researcher repository
│   ├── participants.ts     # Participant repository
│   ├── tasks.ts           # Task repository
│   ├── shapeImages.ts     # ShapeImage repository
│   ├── participantTasks.ts # ParticipantTask repository
│   └── index.ts           # Repository exports
└── examples/
    └── repositoryUsage.ts  # Usage examples
```

## Key Features

### Type Safety

- All operations are fully typed with TypeScript
- Interfaces define clear contracts for data structures
- Runtime type checking through Drizzle ORM

### Junction Table Management

- Proper many-to-many relationship handling
- Atomic operations for adding/removing relationships
- Count aggregations through joins

### Performance Optimization

- Selective field loading (avoid loading blob data in lists)
- Efficient joins for related data
- Grouped queries for statistics

### Error Handling

- Comprehensive try-catch blocks
- Meaningful error messages
- Graceful fallbacks for missing data

## Repository Methods

### Standard CRUD Operations

```typescript
// Available in all repositories
getAll(): Promise<T[]>
getById(id: string): Promise<T | null>
create(entity: Omit<T, 'id' | 'createdAt' | 'updateAt'>): Promise<string>
update(id: string, entity: Partial<T>): Promise<boolean>
delete(id: string): Promise<boolean>
```

### Extended Query Methods

```typescript
// Example from ExperimentRepository
getAllWithCounts(): Promise<ExperimentWithCounts[]>
getAllWithResearcher(): Promise<ExperimentWithResearcher[]>
addTaskToExperiment(experimentId: string, taskId: string): Promise<boolean>
removeTaskFromExperiment(experimentId: string, taskId: string): Promise<boolean>
```

### Aggregation Methods

```typescript
// Example from TaskRepository
getSummaries(): Promise<TaskSummary[]>
getByComplexityRange(min: number, max: number): Promise<Task[]>
```

## Usage Examples

### Creating a Research Workflow

```typescript
import { experimentRepository, researcherRepository } from '@/lib/database/repositories';

// Create researcher
const researcherId = await researcherRepository.create({
    firstName: 'Dr. Jane',
    lastName: 'Smith'
});

// Create experiment
const experimentId = await experimentRepository.create({
    title: 'Visual Perception Study',
    description: 'Study on cognitive load',
    createdBy: researcherId,
    isCompleted: 0,
    randomizeTasks: 1,
    gridComplexityBaselineSize: 16
});
```

### Fetching Related Data

```typescript
// Get experiment with all related data
const experiments = await experimentRepository.getAllWithResearcher();
const participants = await participantRepository.getExperimentParticipants(experimentId);
const tasks = await experimentRepository.getExperimentTasks(experimentId);
```

### Analytics and Reporting

```typescript
// Get performance analytics
const taskAnalysis = await taskRepository.getSummaries();
const participantPerformance = await participantTaskRepository.getByExperiment(experimentId);
```

## Database Schema Alignment

The models and repositories are designed to work seamlessly with the existing SQLite database schema:

- **Field names** match database column names exactly
- **Data types** are properly mapped (string IDs, number scores, etc.)
- **Foreign key relationships** are maintained through proper joins
- **Timestamps** use ISO string format as stored in database

## Best Practices

### Repository Usage

1. Always use repository instances exported from index
2. Handle errors appropriately in calling code
3. Use typed interfaces for better IntelliSense
4. Prefer specific query methods over generic queries

### Performance Considerations

1. Use `WithCounts` methods for list views requiring statistics
2. Use `getById` for detail views to avoid unnecessary joins
3. Be mindful of N+1 query problems in loops
4. Consider pagination for large datasets

### Data Integrity

1. Always validate input data before creating entities
2. Use transactions for operations affecting multiple tables
3. Handle foreign key constraints appropriately
4. Implement proper cleanup for orphaned records

## Future Enhancements

### Possible Improvements

1. **Pagination**: Add limit/offset support to list methods
2. **Search**: Implement full-text search capabilities
3. **Caching**: Add Redis caching layer for frequently accessed data
4. **Validation**: Add schema validation using Zod or similar
5. **Transactions**: Implement atomic operations for complex workflows
6. **Audit Trail**: Add change tracking for research compliance

### Migration Support

The repository pattern makes it easy to:

- Add new fields to entities
- Implement new relationships
- Migrate to different database systems
- Add business logic layers

## Testing

The repository pattern facilitates testing by:

- Allowing easy mocking of database operations
- Providing consistent interfaces for all entities
- Enabling unit tests for business logic
- Supporting integration tests with test databases

## Conclusion

This implementation provides a robust, type-safe, and maintainable foundation for the Cognitive Load Measurer project's data layer. The clean separation of concerns between models and repositories, combined with comprehensive TypeScript typing, ensures both developer productivity and code reliability.
