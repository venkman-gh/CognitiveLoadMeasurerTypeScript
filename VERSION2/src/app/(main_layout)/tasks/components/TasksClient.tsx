'use client';

import {
    Card,
    CardContent,
    CardDescription,
    CardHeader,
    CardTitle,
} from '@/components/ui/card';
import {Badge} from '@/components/ui/badge';
import {formatDate} from '@/lib/utils';
import {Search} from 'lucide-react';
import AddTaskDialog from '@/app/(main_layout)/tasks/components/AddTaskDialog';
import {TaskWithShapes} from '@/lib/database/models';
import {useState} from 'react';
import {Input} from '@/components/ui/input';
import TaskActionDialogs from './TaskActionDialogs';
import {
    Tooltip,
    TooltipContent,
    TooltipTrigger,
} from '@/components/ui/tooltip';
import TaskGrid from '@/components/shared/TaskGrid';

interface TasksClientProps {
    initialTasks: TaskWithShapes[];
}

export default function TasksClient({initialTasks}: TasksClientProps) {
    const [tasks, setTasks] = useState<TaskWithShapes[]>(initialTasks);
    const [searchTerm, setSearchTerm] = useState('');
    const filteredTasks = tasks.filter(task =>
        task.description.toLowerCase().includes(searchTerm.toLowerCase())
    );

    function handleTaskAdded(newTask: TaskWithShapes) {
        setTasks(prev => [...prev, newTask]);
    }

    function handleTaskUpdated(updatedTask: TaskWithShapes) {
        setTasks(prev =>
            prev.map(task =>
                task.id === updatedTask.id ? updatedTask : task
            )
        )
    }

    function handleTaskDeleted(deletedTask: TaskWithShapes) {
        setTasks(prev =>
            prev.filter(task => task.id !== deletedTask.id)
        );
    }

    return (
        <div className='space-y-8'>
            {/* Header */}
            <div className='flex items-center justify-between'>
                <div>
                    <h1 className='text-3xl font-bold'>Tasks</h1>
                    <p className='text-muted-foreground'>
                        Create and manage tasks
                    </p>
                </div>

                <div>
                    <AddTaskDialog onTaskAdded={handleTaskAdded}/>
                </div>
            </div>

            {/* Tasks Overview */}
            <Card>
                <CardHeader>
                    <CardTitle>Browse tasks</CardTitle>
                    <CardDescription>
                        There {tasks.length === 1 ? 'is ' : 'are '}
                        <b>{tasks.length}</b> task
                        {tasks.length === 1 ? '' : 's'} in your library.
                    </CardDescription>
                </CardHeader>

                <CardContent>
                    {/* Filters */}
                    <div className='flex items-center space-x-2 mb-6'>
                        <Search className='h-4 w-4'/>
                        <Input
                            placeholder='Search tasks by description...'
                            value={searchTerm}
                            onChange={e => setSearchTerm(e.target.value)}
                            className='max-w-sm'
                        />

                        {/* TODO: Filter on munzner ranking and/or complexity score?*/}
                    </div>

                    {tasks.length === 0
                        ? (<div className='text-center py-8'>
                            <div className='text-muted-foreground mb-4'>
                                No tasks exist
                            </div>
                            <AddTaskDialog onTaskAdded={handleTaskAdded}/>
                        </div>)
                        : (filteredTasks.length === 0
                                ? (<div className='text-center py-8'>
                                    <p className='text-muted-foreground'>
                                        No shapes found matching your search.
                                    </p>
                                </div>)
                                : (<div className='grid gap-6 md:grid-cols-2 lg:grid-cols-3 xl:grid-cols-4'>
                                    {filteredTasks.map(task => (
                                        <Card key={task.id} className='overflow-hidden'>
                                            <CardHeader>
                                                <div className='flex items-start justify-between'>
                                                    <div>
                                                        <CardTitle className='text-lg'>
                                                            Task #{task.nr}
                                                        </CardTitle>
                                                        <CardDescription className='text-sm line-clamp-1'>
                                                            {task.description}
                                                        </CardDescription>
                                                    </div>

                                                    <Tooltip>
                                                        <TooltipTrigger asChild>
                                                            <Badge variant='outline'>
                                                                {task.complexityScore.toFixed(2)}
                                                            </Badge>
                                                        </TooltipTrigger>
                                                        <TooltipContent>Complexity score</TooltipContent>
                                                    </Tooltip>
                                                </div>
                                            </CardHeader>

                                            <CardContent className='space-y-4'>
                                                {/* Task Preview */}
                                                <div className='flex justify-center'>
                                                    <TaskGrid
                                                        task={task}
                                                        mode='preview'
                                                        showSolution={true}
                                                        interactive={false}
                                                        className='w-full h-full'
                                                    />
                                                </div>

                                                {/* Task Info */}
                                                <div className='grid grid-cols-2 gap-4 text-sm'>
                                                    <div>
                                                        <h2 className='text-muted-foreground'>Grid Size</h2>
                                                        <p className='font-medium'>
                                                            {task.rows}×{task.columns}
                                                        </p>
                                                    </div>

                                                    <div>
                                                        <h2 className='text-muted-foreground'>Solution</h2>
                                                        <p className='font-medium'>
                                                            {task.solutionRow}, {task.solutionColumn}
                                                        </p>
                                                    </div>

                                                    <div>
                                                        <h2 className='text-muted-foreground'>Ranking</h2>
                                                        <p className='font-medium'>{task.munznerRankingCsv}</p>
                                                    </div>

                                                    <div>
                                                        <div className='text-muted-foreground'>Animation</div>
                                                        <div className='font-medium'>
                                                            {task.enableAnimation ? 'Yes' : 'No'}
                                                        </div>
                                                    </div>
                                                </div>

                                                {/* Actions */}
                                                <div className='flex justify-between items-center'>
                                                    <p className='text-xs text-muted-foreground'>
                                                        {formatDate(task.createdAt, false)}
                                                    </p>

                                                    <TaskActionDialogs
                                                        task={task}
                                                        onTaskUpdated={handleTaskUpdated}
                                                        onTaskDeleted={handleTaskDeleted}
                                                    />
                                                </div>
                                            </CardContent>
                                        </Card>
                                    ))}
                                </div>)
                        )}
                </CardContent>
            </Card>
        </div>
    );
}
