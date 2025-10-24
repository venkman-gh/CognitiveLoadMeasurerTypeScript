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
import {Plus} from 'lucide-react';
import type {
    ExperimentWithResearcher,
    Researcher,
} from '@/lib/database/models';
import {toast} from 'sonner';

interface AddExperimentDialogProps {
    researchers: Researcher[];
    onExperimentAdded: (newExperiment: ExperimentWithResearcher) => void;
}

export default function AddExperimentDialog({
                                                researchers,
                                                onExperimentAdded,
                                            }: AddExperimentDialogProps) {
    const [isOpen, setIsOpen] = useState(false);
    const [isSubmitting, setIsSubmitting] = useState(false);

    // Form fields
    const [title, setTitle] = useState('');
    const [description, setDescription] = useState('');
    const [debriefingDescription, setDebriefingDescription] = useState('');
    const [searchTerm, setSearchTerm] = useState('');
    const filteredResearchers = researchers.filter(researcher =>
        researcher.firstName.toLowerCase().includes(searchTerm.toLowerCase()) ||
        researcher.lastName.toLowerCase().includes(searchTerm.toLowerCase())
    );
    const [createdBy, setCreatedBy] = useState('');
    const [randomizeTasks, setRandomizeTasks] = useState(false);

    async function handleAddExperiment() {
        if (!title.trim()) return toast.error('Please enter a title');
        if (!createdBy) return toast.error('Please select a researcher');

        setIsSubmitting(true);

        try {
            toast.promise(
                async () => {
                    // TODO: calculate and set grid complexity baseline size

                    const response = await fetch('/api/experiments', {
                        method: 'POST',
                        headers: {'Content-Type': 'application/json'},
                        body: JSON.stringify({
                            title: title.trim(),
                            description: description.trim() || null,
                            debriefingDescription: debriefingDescription.trim() || null,
                            createdBy,
                            randomizeTasks: randomizeTasks ? 1 : 0,
                            gridComplexityBaselineSize: 0,
                            isCompleted: 0,
                        }),
                    });

                    if (!response.ok) {
                        const error = await response.json();
                        throw new Error(error.error || 'Failed to create experiment');
                    }

                    const newExperiment = await response.json();
                    onExperimentAdded(newExperiment);

                    // Reset state and close dialog
                    setTitle('');
                    setDescription('');
                    setDebriefingDescription('');
                    setCreatedBy('');
                    setRandomizeTasks(false);
                    setIsOpen(false);
                },
                {
                    loading: 'Creating experiment...',
                    success: 'Experiment created successfully!',
                    error: 'An error occurred while creating the experiment',
                }
            );
        } catch (error) {
            console.error('Error creating experiment:', error);
        } finally {
            setIsSubmitting(false);
        }
    }

    return (
        <div>
            <Button
                onClick={() => setIsOpen(true)}
                variant='red'>
                <Plus/>
                Create experiment
            </Button>

            {/* Add experiment dialog */}
            <Dialog open={isOpen} onOpenChange={setIsOpen}>
                <DialogContent className='overflow-y-auto'>
                    <DialogHeader>
                        <DialogTitle>Create New Experiment</DialogTitle>
                        <DialogDescription>
                            Set up a new experiment by entering a title and researcher.
                        </DialogDescription>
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

                        {/* Debriefing Description */}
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
                                id='randomizeTasks'
                                checked={randomizeTasks}
                                onCheckedChange={checked => setRandomizeTasks(checked as boolean)}
                                disabled={isSubmitting}
                            />
                            <Label
                                htmlFor='randomizeTasks'
                                className='text-sm font-medium'>
                                Randomize task order
                            </Label>
                        </div>

                        <DialogFooter>
                            <DialogClose asChild>
                                <Button
                                    onClick={() => {
                                        setTitle('')
                                        setDescription('')
                                        setDebriefingDescription('')
                                        setSearchTerm('')
                                        setCreatedBy('')
                                        setRandomizeTasks(false)
                                    }}
                                    disabled={isSubmitting}
                                    variant='ghost'>
                                    Cancel
                                </Button>
                            </DialogClose>

                            <Button
                                disabled={isSubmitting}
                                onClick={handleAddExperiment}
                                type='submit'
                                variant='red'>
                                <Plus/>
                                {isSubmitting ? 'Creating...' : 'Create Experiment'}
                            </Button>
                        </DialogFooter>
                    </form>
                </DialogContent>
            </Dialog>
        </div>
    );
}
