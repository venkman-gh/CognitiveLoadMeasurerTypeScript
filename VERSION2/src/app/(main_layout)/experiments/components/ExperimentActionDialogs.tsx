'use client';

import {useState} from 'react';
import {Button} from '@/components/ui/button';
import {Input} from '@/components/ui/input';
import {Textarea} from '@/components/ui/textarea';
import {
    Dialog,
    DialogClose,
    DialogContent,
    DialogDescription,
    DialogFooter,
    DialogHeader,
    DialogTitle,
} from '@/components/ui/dialog';
import {Label} from '@/components/ui/label';
import {
    Select,
    SelectContent,
    SelectItem,
    SelectTrigger,
    SelectValue,
} from '@/components/ui/select';
import {Checkbox} from '@/components/ui/checkbox';
import {Pencil, Trash2, Eye, Play, BarChart3, Save} from 'lucide-react';
import {
    Tooltip,
    TooltipContent,
    TooltipTrigger,
} from '@/components/ui/tooltip';
import type {
    ExperimentWithResearcher,
    Researcher,
} from '@/lib/database/models';
import {toast} from 'sonner';
import {formatDate} from '@/lib/utils';

interface ExperimentActionDialogsProps {
    experiment: ExperimentWithResearcher;
    researchers: Researcher[];
    onExperimentUpdated: (updatedExperiment: ExperimentWithResearcher) => void;
    onExperimentDeleted: (deletedExperiment: ExperimentWithResearcher) => void;
}

export default function ExperimentActionDialogs({
                                                    experiment,
                                                    researchers,
                                                    onExperimentUpdated,
                                                    onExperimentDeleted,
                                                }: ExperimentActionDialogsProps) {
    const [isEditOpen, setIsEditOpen] = useState(false);
    const [isDeleteOpen, setIsDeleteOpen] = useState(false);
    const [isViewOpen, setIsViewOpen] = useState(false);
    const [isSubmitting, setIsSubmitting] = useState(false);

    // Form fields
    const [title, setTitle] = useState(experiment.title);
    const [description, setDescription] = useState(experiment.description || '');
    const [debriefingDescription, setDebriefingDescription] = useState(experiment.debriefingDescription || '');
    const [searchTerm, setSearchTerm] = useState('');
    const filteredResearchers = researchers.filter(researcher =>
        researcher.firstName.toLowerCase().includes(searchTerm.toLowerCase()) ||
        researcher.lastName.toLowerCase().includes(searchTerm.toLowerCase())
    );
    const [createdBy, setCreatedBy] = useState(experiment.createdBy);
    const [randomizeTasks, setRandomizeTasks] = useState(Boolean(experiment.randomizeTasks));
    const [isCompleted, setIsCompleted] = useState(Boolean(experiment.isCompleted));
    const [gridComplexityBaselineSize, setGridComplexityBaselineSize] = useState(experiment.gridComplexityBaselineSize);

    async function handleEditExperiment() {
        if (!title.trim()) return toast.error('Please enter a title');
        if (!createdBy) return toast.error('Please select a researcher');

        setIsSubmitting(true);

        try {
            toast.promise(
                async () => {
                    // TODO: calculate and set grid complexity baseline size

                    const response = await fetch(`/api/experiments/${experiment.id}`, {
                        method: 'PATCH',
                        headers: {'Content-Type': 'application/json'},
                        body: JSON.stringify({
                            title: title.trim(),
                            description: description.trim(),
                            debriefingDescription: debriefingDescription.trim(),
                            createdBy,
                            randomizeTasks,
                            isCompleted,
                            gridComplexityBaselineSize,
                        }),
                    });

                    if (!response.ok) {
                        const error = await response.json();
                        throw new Error(error.error || 'Failed to update experiment');
                    }

                    const updatedExperiment = await response.json();
                    onExperimentUpdated(updatedExperiment);
                    setIsEditOpen(false);
                },
                {
                    loading: 'Updating experiment...',
                    success: 'Experiment updated successfully',
                    error: 'Failed to update experiment',
                }
            );
        } catch (error) {
            console.error('Error updating experiment:', error);
        } finally {
            setIsSubmitting(false);
        }
    }

    async function handleDeleteExperiment() {
        setIsSubmitting(true);

        try {
            toast.promise(
                async () => {
                    const response = await fetch(`/api/experiments/${experiment.id}`, {
                        method: 'DELETE',
                    });

                    if (!response.ok) {
                        const error = await response.json();
                        throw new Error(error.error || 'Failed to delete experiment');
                    }

                    onExperimentDeleted(experiment);
                    setIsDeleteOpen(false);
                },
                {
                    loading: 'Deleting experiment...',
                    success: 'Experiment deleted successfully',
                    error: 'Failed to delete experiment',
                }
            );
        } catch (error) {
            console.error('Error deleting experiment:', error);
        } finally {
            setIsSubmitting(false);
        }
    }

    function handlePlayClick() {
        // TODO: implement play functionality
        toast.info('Play functionality will be implemented');
    }

    function handleStatsClick() {
        // TODO: implement statistics functionality
        toast.info('Statistics functionality will be implemented');
    }

    return (
        <div className='flex space-x-1'>
            {/* View Button */}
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
                    <p>Preview experiment</p>
                </TooltipContent>
            </Tooltip>

            {/* Edit Button */}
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
                    <p>Edit experiment</p>
                </TooltipContent>
            </Tooltip>

            {/* Play/Stats Button */}
            <Tooltip>
                <TooltipTrigger asChild>
                    <Button
                        className={experiment.isCompleted ? 'text-blue-600' : 'text-green-600'}
                        variant='ghost'
                        size='sm'
                        onClick={() => experiment.isCompleted ? handleStatsClick() : handlePlayClick()}>
                        {experiment.isCompleted ? <BarChart3/> : <Play/>}
                    </Button>
                </TooltipTrigger>
                <TooltipContent>
                    {experiment.isCompleted ? <p>View experiment stats</p> : <p>Start experiment</p>}
                </TooltipContent>
            </Tooltip>

            {/* Delete Button */}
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
                    <p>Delete experiment</p>
                </TooltipContent>
            </Tooltip>

            {/* View Dialog */}
            <Dialog open={isViewOpen} onOpenChange={setIsViewOpen}>
                <DialogContent>
                    <DialogHeader>
                        <DialogTitle>{experiment.title}</DialogTitle>
                        <DialogDescription>Experiment Details</DialogDescription>
                    </DialogHeader>

                    <div className='space-y-4'>
                        <div>
                            <h2 className='text-sm font-medium'>Description</h2>
                            <p className='text-sm text-muted-foreground'>
                                {experiment.description || 'No description provided'}
                            </p>
                        </div>

                        <div>
                            <h2 className='text-sm font-medium'>Debriefing Description</h2>
                            <p className='text-sm text-muted-foreground'>
                                {experiment.debriefingDescription || 'No debriefing description provided'}
                            </p>
                        </div>

                        <div className='grid grid-cols-2'>
                            <div>
                                <h2 className='text-sm font-medium'>Researcher</h2>
                                <p className='text-sm text-muted-foreground'>
                                    {experiment.researcher.firstName}{' '}
                                    {experiment.researcher.lastName}
                                </p>
                            </div>

                            <div>
                                <h2 className='text-sm font-medium'>Status</h2>
                                <p className='text-sm text-muted-foreground'>
                                    {experiment.isCompleted ? 'Completed' : 'Active'}
                                </p>
                            </div>
                        </div>

                        <div className='grid grid-cols-3'>
                            <div>
                                <h2 className='text-sm font-medium'>Participants</h2>
                                <p className='text-sm text-muted-foreground'>
                                    {experiment.participantCount}
                                </p>
                            </div>

                            <div>
                                <h2 className='text-sm font-medium'>Tasks</h2>
                                <p className='text-sm text-muted-foreground'>
                                    {experiment.taskCount}
                                </p>
                            </div>

                            <div>
                                <h2 className='text-sm font-medium'>Grid complexity</h2>
                                <p className='text-sm text-muted-foreground'>
                                    {experiment.gridComplexityBaselineSize}
                                </p>
                            </div>
                        </div>

                        <div>
                            <h2 className='text-sm font-medium'>Randomize Tasks</h2>
                            <p className='text-sm text-muted-foreground'>
                                {experiment.randomizeTasks ? 'Yes' : 'No'}
                            </p>
                        </div>

                        <div>
                            <h2 className='text-sm font-medium'>Created at</h2>
                            <p className='text-sm text-muted-foreground'>
                                {formatDate(experiment.createdAt)}
                            </p>
                        </div>
                    </div>

                    <DialogFooter>
                        <DialogClose asChild>
                            <Button disabled={isSubmitting} variant='ghost'>
                                Close
                            </Button>
                        </DialogClose>
                    </DialogFooter>
                </DialogContent>
            </Dialog>

            {/* Edit Dialog */}
            <Dialog open={isEditOpen} onOpenChange={setIsEditOpen}>
                <DialogContent className='overflow-y-auto'>
                    <DialogHeader>
                        <DialogTitle>Edit experiment</DialogTitle>
                        <DialogDescription>Update experiment details</DialogDescription>
                    </DialogHeader>

                    <form
                        className='space-y-4'
                        onSubmit={e => e.preventDefault()}>
                        {/* Title */}
                        <div>
                            <h2 className='text-sm font-medium'>Title*</h2>
                            <Input
                                value={title}
                                onChange={e => setTitle(e.target.value)}
                                placeholder='Enter experiment title...'
                                disabled={isSubmitting}
                                className={!title.trim() ? 'border-red-300' : ''}
                            />
                        </div>

                        {/* Description */}
                        <div>
                            <h2 className='text-sm font-medium'>Description</h2>
                            <Textarea
                                value={description}
                                onChange={e => setDescription(e.target.value)}
                                placeholder='Enter experiment description...'
                                disabled={isSubmitting}
                                rows={3}
                            />
                        </div>

                        {/* Debriefing description */}
                        <div>
                            <h2 className='text-sm font-medium'>Debriefing description</h2>
                            <Textarea
                                value={debriefingDescription}
                                onChange={e => setDebriefingDescription(e.target.value)}
                                placeholder='Enter debriefing description...'
                                disabled={isSubmitting}
                                rows={3}
                            />
                        </div>

                        {/* Researcher */}
                        {/* TODO: Fix: Selection box gets unfocused after typing a search term with no hits. Somehow this works in AddExperimentDialog */}
                        <div>
                            <h2 className='text-sm font-medium'>Researcher*</h2>
                            <Select
                                value={createdBy}
                                onValueChange={setCreatedBy}
                                disabled={isSubmitting}>
                                <SelectTrigger>
                                    <SelectValue placeholder='Select a researcher'/>
                                </SelectTrigger>

                                <SelectContent className='p-2'>
                                    <Input
                                        placeholder="Search researcher..."
                                        value={searchTerm}
                                        onChange={(e) => setSearchTerm(e.target.value)}
                                        onClick={(e) => e.stopPropagation()}
                                        onKeyDown={(e) => e.stopPropagation()}
                                        className="mb-2"
                                    />

                                    {searchTerm.length === 0
                                        ? (researchers.map(researcher => (
                                                <SelectItem key={researcher.id} value={researcher.id}>
                                                    {researcher.firstName} {researcher.lastName}
                                                </SelectItem>))
                                        )
                                        : (filteredResearchers.length !== 0
                                                ? (filteredResearchers.map(researcher => (
                                                    <SelectItem key={researcher.id} value={researcher.id}>
                                                        {researcher.firstName} {researcher.lastName}
                                                    </SelectItem>
                                                )))
                                                : (<div className="px-2 py-1 text-sm text-gray-500">
                                                    No researchers found
                                                </div>)
                                        )
                                    }
                                </SelectContent>
                            </Select>
                        </div>

                        {/* Randomize Tasks */}
                        <div className='flex items-center space-x-2'>
                            <Checkbox
                                id='edit-randomizeTasks'
                                checked={randomizeTasks}
                                onCheckedChange={(checked) => setRandomizeTasks(checked as boolean)}
                                disabled={isSubmitting}
                            />
                            <Label
                                htmlFor='edit-randomizeTasks'
                                className='text-sm font-medium'>
                                Randomize task order
                            </Label>
                        </div>

                        {/* Is Completed */}
                        <div className='flex items-center space-x-2'>
                            <Checkbox
                                id='edit-isCompleted'
                                checked={isCompleted}
                                onCheckedChange={checked => setIsCompleted(checked as boolean)}
                                disabled={isSubmitting}
                            />
                            <Label
                                htmlFor='edit-isCompleted'
                                className='text-sm font-medium'>
                                Mark as completed
                            </Label>
                        </div>

                        <DialogFooter>
                            <DialogClose asChild>
                                <Button
                                    onClick={() => {
                                        setTitle(experiment.title);
                                        setDescription(experiment.description || '');
                                        setDebriefingDescription(experiment.debriefingDescription || '');
                                        setSearchTerm('')
                                        setCreatedBy(experiment.createdBy);
                                        setRandomizeTasks(Boolean(experiment.randomizeTasks));
                                        setIsCompleted(Boolean(experiment.isCompleted));
                                    }}
                                    disabled={isSubmitting}
                                    variant='ghost'>
                                    Cancel
                                </Button>
                            </DialogClose>

                            <Button
                                disabled={isSubmitting}
                                onClick={handleEditExperiment}
                                type='submit'
                                variant='red'>
                                <Save/>
                                {isSubmitting ? 'Saving...' : 'Save changes'}
                            </Button>
                        </DialogFooter>
                    </form>
                </DialogContent>
            </Dialog>

            {/* Delete Dialog */}
            <Dialog open={isDeleteOpen} onOpenChange={setIsDeleteOpen}>
                <DialogContent>
                    <DialogHeader>
                        <DialogTitle>Delete experiment</DialogTitle>
                        <DialogDescription>
                            Are you sure you want to delete this experiment?
                            This action cannot be undone.
                        </DialogDescription>
                    </DialogHeader>

                    <div className='bg-amber-50 border border-amber-200 rounded p-3'>
                        <p className='text-sm text-amber-900'>
                            <b>⚠️ Warning:</b> This experiment has {' '}
                            {experiment.participantCount} participant
                            {experiment.participantCount !== 1 ? 's' : ''}. Deleting this
                            experiment will also delete all associated participants.
                        </p>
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
                            onClick={handleDeleteExperiment}
                            variant='destructive'>
                            <Trash2/>
                            {isSubmitting ? 'Deleting...' : 'Delete Experiment'}
                        </Button>
                    </DialogFooter>
                </DialogContent>
            </Dialog>
        </div>
    );
}
