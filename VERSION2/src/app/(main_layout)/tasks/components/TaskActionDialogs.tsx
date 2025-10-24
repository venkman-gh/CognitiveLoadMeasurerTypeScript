import {Button} from '@/components/ui/button';
import {TaskWithShapes} from '@/lib/database/models';
import {useState} from 'react';
import {Eye, Pencil, Trash2} from 'lucide-react';
import {
    Tooltip,
    TooltipContent,
    TooltipTrigger,
} from '@/components/ui/tooltip';
import {
    Dialog,
    DialogClose,
    DialogContent,
    DialogDescription,
    DialogFooter,
    DialogHeader,
    DialogTitle,
} from '@/components/ui/dialog';
import TaskGrid from '@/components/shared/TaskGrid';
import EditTaskDialog from './EditTaskDialog';
import {toast} from "sonner";
import {Card, CardContent, CardHeader} from "@/components/ui/card";

interface TaskActionDialogsProps {
    task: TaskWithShapes;
    onTaskUpdated: (updatedTask: TaskWithShapes) => void;
    onTaskDeleted: (deletedTask: TaskWithShapes) => void;
}

export default function TaskActionDialogs({
                                              task,
                                              onTaskUpdated,
                                              onTaskDeleted,
                                          }: TaskActionDialogsProps) {
    const [isViewOpen, setIsViewOpen] = useState(false);
    const [isEditOpen, setIsEditOpen] = useState(false);
    const [isDeleteOpen, setIsDeleteOpen] = useState(false);
    const [isSubmitting, setIsSubmitting] = useState(false);

    async function handleDeleteTask() {
        setIsSubmitting(true);

        try {
            toast.promise(
                async () => {
                    const response = await fetch(`/api/tasks/${task.id}`, {
                        method: 'DELETE',
                    });

                    if (!response.ok) {
                        const error = await response.json();
                        throw new Error(error.error || 'Failed to delete task');
                    }

                    onTaskDeleted(task);
                    setIsDeleteOpen(false);
                },
                {
                    loading: 'Deleting task...',
                    success: 'Task deleted successfully',
                    error: 'Failed to delete task'
                }
            );
        } catch (error) {
            console.error('Error deleting task:', error);
        } finally {
            setIsSubmitting(false);
        }
    }

    return (
        <div className='space-x-2'>
            {/* View button */}
            <Tooltip>
                <TooltipTrigger asChild>
                    <Button
                        variant='ghost'
                        size='sm'
                        onClick={() => setIsViewOpen(true)}>
                        <Eye/>
                    </Button>
                </TooltipTrigger>
                <TooltipContent>
                    <p>View this task in fullscreen</p>
                </TooltipContent>
            </Tooltip>

            {/* Edit button */}
            <Tooltip>
                <TooltipTrigger asChild>
                    <Button
                        variant='ghost'
                        size='sm'
                        onClick={() => setIsEditOpen(true)}>
                        <Pencil/>
                    </Button>
                </TooltipTrigger>
                <TooltipContent>
                    <p>Edit this task</p>
                </TooltipContent>
            </Tooltip>

            <Tooltip>
                <TooltipTrigger asChild>
                    <Button
                        className='text-red-600 hover:text-red-700 hover:bg-red-50'
                        variant='ghost'
                        size='sm'
                        onClick={() => setIsDeleteOpen(true)}>
                        <Trash2/>
                    </Button>
                </TooltipTrigger>
                <TooltipContent>
                    <p>Delete this task</p>
                </TooltipContent>
            </Tooltip>

            {/* View Task Dialog */}
            <Dialog open={isViewOpen} onOpenChange={setIsViewOpen}>
                <DialogContent size='lg' className='p-0 w-[85h] h-[85vh] flex flex-col'>
                    <DialogHeader className='p-6 pb-4'>
                        <DialogTitle>Task #{task.nr} - Preview</DialogTitle>
                        <DialogDescription>{task.description}</DialogDescription>
                    </DialogHeader>

                    <div className='flex p-6 pb-0 pt-0 min-h-0'>
                        <div className='h-full w-full flex items-center justify-center [&>*]:!max-h-full [&>*]:!h-full'>
                            <TaskGrid
                                task={task}
                                mode='preview'
                                showSolution={false}
                                interactive={false}
                                className='w-full h-full'
                            />
                        </div>
                    </div>

                    <DialogFooter className='p-6'>
                        <DialogClose asChild>
                            <Button variant='ghost'>
                                Close
                            </Button>
                        </DialogClose>
                    </DialogFooter>
                </DialogContent>
            </Dialog>

            {/* Edit Task Dialog */}
            <EditTaskDialog
                task={task}
                open={isEditOpen}
                onOpenChange={setIsEditOpen}
                onTaskUpdated={onTaskUpdated}
            />

            {/* Delete Task Dialog */}
            <Dialog open={isDeleteOpen} onOpenChange={setIsDeleteOpen}>
                <DialogContent>
                    <DialogHeader>
                        <DialogTitle>Delete Task</DialogTitle>
                        <DialogDescription>
                            Are you sure you want to delete this task? This action cannot be
                            undone.
                        </DialogDescription>
                    </DialogHeader>

                    {/* Task Preview */}
                    <div className='space-y-4'>
                        <Card>
                            <CardContent>
                                <div className='flex justify-between'>
                                    <p className='text-muted-foreground'>Task #:</p>
                                    <p className='font-medium'>{task.nr}</p>
                                </div>

                                <div className='flex justify-between'>
                                    <p className='text-muted-foreground'>Description:</p>
                                    <p className='font-medium truncate max-w-[300px]'>{task.description}</p>
                                </div>

                                <div className='flex justify-between'>
                                    <p className='text-muted-foreground'>Grid size:</p>
                                    <p className='font-medium'>{task.rows} × {task.columns}</p>
                                </div>

                                <div className='flex justify-between'>
                                    <p className='text-muted-foreground'>Complexity score:</p>
                                    <p className='font-medium'>{task.complexityScore.toFixed(2)}</p>
                                </div>
                            </CardContent>
                        </Card>

                        <div className='bg-amber-50 border border-amber-200 rounded p-3'>
                            <p className='text-sm text-amber-900'>
                                <b>⚠️ Warning:</b>{' '}
                                Deleting this task will permanently remove it from your
                                library. Any experiments using this task may be affected
                            </p>
                        </div>
                    </div>

                    <DialogFooter>
                        <DialogClose asChild>
                            <Button
                                disabled={isSubmitting}
                                variant='ghost'>
                                Cancel
                            </Button>
                        </DialogClose>

                        <Button
                            disabled={isSubmitting}
                            onClick={handleDeleteTask}
                            variant='destructive'>
                            <Trash2/>
                            {isSubmitting ? 'Deleting...' : 'Delete Task'}
                        </Button>
                    </DialogFooter>
                </DialogContent>
            </Dialog>
        </div>
    );
}

// function TaskDetailView({task}: { task: (typeof mockTasks)[0] }) {
//     const taskWithShapes = getTaskWithShapes(task.id);
//
//     return (
//         <div className='space-y-6'>
//             {/* Task Grid Visualization */}
//             <div className='text-center'>
//                 <h3 className='text-lg font-medium mb-4'>Grid Preview</h3>
//                 <div className='inline-block p-4 border rounded-lg bg-gray-50'>
//                     <div
//                         className='grid gap-1 mx-auto'
//                         style={{
//                             gridTemplateColumns: `repeat(${Math.min(task.columns, 20)}, 1fr)`,
//                             backgroundColor: task.hexBackgroundColor,
//                             padding: '8px',
//                             borderRadius: '4px',
//                         }}>
//                         {Array.from({
//                             length: Math.min(task.rows * task.columns, 400),
//                         }).map((_, index) => {
//                             const row = Math.floor(index / Math.min(task.columns, 20));
//                             const col = index % Math.min(task.columns, 20);
//                             const isSolution =
//                                 row === task.solutionRow && col === task.solutionColumn;
//
//                             return (
//                                 <div
//                                     key={index}
//                                     className='w-4 h-4 border border-gray-300/50 flex items-center justify-center text-xs'
//                                     style={{
//                                         color: getContrastColor(task.hexBackgroundColor),
//                                         backgroundColor: isSolution
//                                             ? 'rgba(255,255,255,0.5)'
//                                             : 'transparent',
//                                     }}>
//                                     {isSolution && '★'}
//                                 </div>
//                             );
//                         })}
//                     </div>
//                 </div>
//             </div>
//
//             {/* Task Configuration Details */}
//             <div className='grid gap-6 md:grid-cols-2'>
//                 <div>
//                     <h3 className='text-lg font-medium mb-4'>Configuration</h3>
//                     <div className='space-y-3 text-sm'>
//                         <div className='flex justify-between'>
//                             <span className='text-muted-foreground'>Description:</span>
//                             <span className='font-medium'>{task.description}</span>
//                         </div>
//                         <div className='flex justify-between'>
//                             <span className='text-muted-foreground'>Grid Size:</span>
//                             <span className='font-medium'>
// 								{task.rows} × {task.columns}
// 							</span>
//                         </div>
//                         <div className='flex justify-between'>
//                             <span className='text-muted-foreground'>Solution Position:</span>
//                             <span className='font-medium'>
// 								({task.solutionRow}, {task.solutionColumn})
// 							</span>
//                         </div>
//                         <div className='flex justify-between'>
//                             <span className='text-muted-foreground'>Background Color:</span>
//                             <div className='flex items-center space-x-2'>
//                                 <div
//                                     className='w-4 h-4 rounded border'
//                                     style={{backgroundColor: task.hexBackgroundColor}}
//                                 />
//                                 <span className='font-medium'>{task.hexBackgroundColor}</span>
//                             </div>
//                         </div>
//                         <div className='flex justify-between'>
//                             <span className='text-muted-foreground'>Munzner Ranking:</span>
//                             <span className='font-medium'>{task.munznerRankingCsv}</span>
//                         </div>
//                         <div className='flex justify-between'>
//                             <span className='text-muted-foreground'>Animation:</span>
//                             <span className='font-medium'>
// 								{task.enableAnimation ? 'Enabled' : 'Disabled'}
// 							</span>
//                         </div>
//                         <div className='flex justify-between'>
//                             <span className='text-muted-foreground'>Complexity Score:</span>
//                             <span className='font-medium'>{task.complexityScore}</span>
//                         </div>
//                     </div>
//                 </div>
//
//                 <div>
//                     <h3 className='text-lg font-medium mb-4'>Shapes Used</h3>
//                     {taskWithShapes && (
//                         <div className='space-y-4'>
//                             {taskWithShapes.shapes.map(shapeConfig => {
//                                 const shape = getShapeImageById(shapeConfig.shapeImageId);
//                                 const isSolution =
//                                     shapeConfig.shapeImageId === task.solutionShapeImageId;
//
//                                 return (
//                                     <div
//                                         key={shapeConfig.id}
//                                         className='flex items-center space-x-3 p-3 border rounded-lg'>
//                                         <div
//                                             className='w-12 h-12 flex items-center justify-center border rounded bg-white'>
//                                             {shape && (
//                                                 <div
//                                                     dangerouslySetInnerHTML={{
//                                                         __html: decodeSvgData(shape.data),
//                                                     }}
//                                                 />
//                                             )}
//                                         </div>
//                                         <div className='flex-1'>
//                                             <div className='font-medium'>{shape?.fileName}</div>
//                                             <div className='text-sm text-muted-foreground'>
//                                                 {task.enableAnimation &&
//                                                     `Speed: ${shapeConfig.rotationSpeed}, ${
//                                                         shapeConfig.rotateClockwise
//                                                             ? 'Clockwise'
//                                                             : 'Counter-clockwise'
//                                                     }`}
//                                                 {!task.enableAnimation && 'Static'}
//                                             </div>
//                                         </div>
//                                         {isSolution && (
//                                             <Badge variant='default' className='text-xs'>
//                                                 Solution
//                                             </Badge>
//                                         )}
//                                     </div>
//                                 );
//                             })}
//                         </div>
//                     )}
//                 </div>
//             </div>
//         </div>
//     );
// }
