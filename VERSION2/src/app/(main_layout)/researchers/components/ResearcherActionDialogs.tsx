'use client';

import {useState} from 'react';
import {Button} from '@/components/ui/button';
import {Input} from '@/components/ui/input';
import {
    Dialog,
    DialogClose,
    DialogContent,
    DialogDescription,
    DialogFooter,
    DialogHeader,
    DialogTitle,
} from '@/components/ui/dialog';
import {Pencil, Save, Trash2} from 'lucide-react';
import {
    Tooltip,
    TooltipContent,
    TooltipTrigger,
} from '@/components/ui/tooltip';
import type {ResearcherWithCounts} from '@/lib/database/models';
import {toast} from 'sonner';
import {formatDate} from '@/lib/utils';

interface ResearcherActionDialogsProps {
    researcher: ResearcherWithCounts;
    onResearcherUpdated: (updatedResearcher: ResearcherWithCounts) => void;
    onResearcherDeleted: (deletedResearcher: ResearcherWithCounts) => void;
}

export default function ResearcherActionDialogs({
                                                    researcher,
                                                    onResearcherUpdated,
                                                    onResearcherDeleted,
                                                }: ResearcherActionDialogsProps) {
    const [isEditOpen, setIsEditOpen] = useState(false);
    const [isDeleteOpen, setIsDeleteOpen] = useState(false);
    const [isSubmitting, setIsSubmitting] = useState(false);

    // Form fields for editing the researcher
    const [firstName, setFirstName] = useState(researcher.firstName);
    const [lastName, setLastName] = useState(researcher.lastName);

    async function handleEditResearcher() {
        if (!firstName.trim()) return toast.error('Please enter a first name');
        if (!lastName.trim()) return toast.error('Please enter a last name');

        if (firstName.length > 100) return toast.error('First name must be 100 characters or less');
        if (lastName.length > 100) return toast.error('Last name must be 100 characters or less');

        setIsSubmitting(true);

        try {
            toast.promise(
                async () => {
                    const response = await fetch(`/api/researchers/${researcher.id}`, {
                        method: 'PATCH',
                        headers: {'Content-Type': 'application/json'},
                        body: JSON.stringify({
                            firstName: firstName.trim(),
                            lastName: lastName.trim(),
                        }),
                    });

                    if (!response.ok) {
                        const error = await response.json();
                        throw new Error(error.error || 'Failed to update researcher');
                    }

                    const updatedResearcher = await response.json();
                    onResearcherUpdated(updatedResearcher);
                    setIsEditOpen(false);
                },
                {
                    loading: 'Updating researcher...',
                    success: 'Researcher updated successfully',
                    error: 'Failed to update researcher',
                }
            );
        } catch (error) {
            console.error('Error updating researcher:', error);
        } finally {
            setIsSubmitting(false);
        }
    }

    async function handleDeleteResearcher() {
        setIsSubmitting(true);

        try {
            toast.promise(
                async () => {
                    const response = await fetch(`/api/researchers/${researcher.id}`, {
                        method: 'DELETE',
                    });

                    if (!response.ok) {
                        const error = await response.json();
                        throw new Error(error.error || 'Failed to delete researcher');
                    }

                    onResearcherDeleted(researcher);
                    setIsDeleteOpen(false);
                },
                {
                    loading: 'Deleting researcher...',
                    success: 'Researcher deleted successfully',
                    error: 'Failed to delete researcher',
                }
            );
        } catch (error) {
            console.error('Error deleting researcher:', error);
        } finally {
            setIsSubmitting(false);
        }
    }

    return (
        <div className='space-x-2'>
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
                    <p>Edit {researcher.firstName} {researcher.lastName}</p>
                </TooltipContent>
            </Tooltip>

            {/* Delete button */}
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
                    <p>Delete {researcher.firstName} {researcher.lastName}</p>
                </TooltipContent>
            </Tooltip>

            {/* Edit Dialog */}
            <Dialog open={isEditOpen} onOpenChange={setIsEditOpen}>
                <DialogContent>
                    <DialogHeader>
                        <DialogTitle>Edit {researcher.firstName} {researcher.lastName}</DialogTitle>
                        <DialogDescription>Update the researcher&apos;s information.</DialogDescription>
                    </DialogHeader>

                    <form className='space-y-4'
                          onSubmit={(e) => e.preventDefault()}>
                        {/* First Name */}
                        <div>
                            <h2 className='text-sm font-medium'>First Name*</h2>
                            <Input
                                value={firstName}
                                onChange={e => setFirstName(e.target.value)}
                                placeholder='Enter first name...'
                                disabled={isSubmitting}
                                className={!firstName.trim() ? 'border-red-300' : ''}
                            />
                        </div>

                        {/* Last Name */}
                        <div>
                            <h2 className='text-sm font-medium'>First Name*</h2>
                            <Input
                                value={lastName}
                                onChange={e => setLastName(e.target.value)}
                                placeholder='Enter last name...'
                                disabled={isSubmitting}
                                className={!lastName.trim() ? 'border-red-300' : ''}
                            />
                        </div>

                        {/* Details */}
                        <div className='text-muted-foreground'>
                            <p><b>Experiments:</b> {researcher.experimentCount}</p>
                            <p><b>Joined:</b> {formatDate(researcher.createdAt, false)}</p>
                        </div>

                        <DialogFooter>
                            <DialogClose asChild>
                                <Button
                                    disabled={isSubmitting}
                                    variant='ghost'
                                    onClick={() => {
                                        setFirstName(researcher.firstName);
                                        setLastName(researcher.lastName);
                                    }}>
                                    Cancel
                                </Button>
                            </DialogClose>

                            <Button
                                disabled={isSubmitting}
                                variant='blue'
                                type='submit'
                                onClick={handleEditResearcher}>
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
                        <DialogTitle>Delete {researcher.firstName} {researcher.lastName}</DialogTitle>
                        <DialogDescription>
                            Are you sure you want to delete this researcher?
                            This action cannot be undone.
                        </DialogDescription>
                    </DialogHeader>

                    {researcher.experimentCount > 0 && (
                        <div className='bg-amber-50 border border-amber-200 rounded p-3'>
                            <p className='text-sm text-amber-900'>
                                <b>⚠️ Warning:</b> This researcher has {' '}
                                <b>{researcher.experimentCount}</b> experiment
                                {researcher.experimentCount !== 1 ? 's' : ''}. Deleting this
                                researcher will also delete all associated experiments.
                            </p>
                        </div>
                    )}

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
                            onClick={handleDeleteResearcher}
                            variant='destructive'>
                            <Trash2/>
                            {isSubmitting ? 'Deleting...' : 'Delete Researcher'}
                        </Button>
                    </DialogFooter>
                </DialogContent>
            </Dialog>
        </div>
    );
}
