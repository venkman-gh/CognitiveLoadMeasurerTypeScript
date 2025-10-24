'use client';

import { useState } from 'react';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import {
	Dialog,
	DialogClose,
	DialogContent,
	DialogDescription,
	DialogFooter,
	DialogHeader,
	DialogTitle,
} from '@/components/ui/dialog';
import { Plus } from 'lucide-react';
import type { ResearcherWithCounts } from '@/lib/database/models';
import { toast } from 'sonner';
import {
	formatFirstName,
	formatLastName,
	validateFormFields,
	validateFirstName,
	validateLastName,
} from '@/lib/utils/researcher';

interface AddResearcherDialogProps {
	onResearcherAdded: (newResearcher: ResearcherWithCounts) => void;
}

export default function AddResearcherDialog({
	onResearcherAdded,
}: AddResearcherDialogProps) {
	const [isOpen, setIsOpen] = useState(false);
	const [isSubmitting, setIsSubmitting] = useState(false);

	// Form fields
	const [firstName, setFirstName] = useState('');
	const [lastName, setLastName] = useState('');
	const [errors, setErrors] = useState<{
		firstName?: string;
		lastName?: string;
	}>({});

	// Add researcher to db
	async function handleAddResearcher() {
		// Validate fields using shared utilities
		const validationErrors = validateFormFields(firstName, lastName);
		if (Object.keys(validationErrors).length > 0) {
			setErrors(validationErrors);
			// show first error to the user
			const firstErr = validationErrors.firstName ?? validationErrors.lastName;
			if (firstErr) toast.error(firstErr);
			return;
		}

		// Format names before sending
		const formattedFirst = formatFirstName(firstName);
		const formattedLast = formatLastName(lastName);
		setFirstName(formattedFirst);
		setLastName(formattedLast);

		setIsSubmitting(true);

		try {
			toast.promise(
				async () => {
					const response = await fetch('/api/researchers', {
						method: 'POST',
						headers: { 'Content-Type': 'application/json' },
						body: JSON.stringify({
							firstName: firstName.trim(),
							lastName: lastName.trim(),
						}),
					});

					if (!response.ok) {
						const error = await response.json();
						throw new Error(error.error || 'Failed to create researcher');
					}

					const idResponse = await response.json();

					// Fetch researcher object by ID key
					const objResponse = await fetch(`/api/researchers/${idResponse}`);

					if (!objResponse.ok) {
						throw new Error('Failed to fetch the created researcher');
					}

					const newResearcher = await objResponse.json();
					onResearcherAdded(newResearcher);

					// Reset state and close dialog
					setFirstName('');
					setLastName('');
					setIsOpen(false);
				},
				{
					loading: 'Creating researcher...',
					success: 'Researcher created successfully!',
					error: 'An error occurred while creating the researcher',
				}
			);
		} catch (error) {
			console.error('Error creating researcher:', error);
		} finally {
			setIsSubmitting(false);
		}
	}

	return (
		<div>
			<Button onClick={() => setIsOpen(true)} variant='blue'>
				<Plus />
				Add researcher
			</Button>

			{/* Add researcher dialog */}
			<Dialog open={isOpen} onOpenChange={setIsOpen}>
				<DialogContent>
					<DialogHeader>
						<DialogTitle>Add New Researcher</DialogTitle>
						<DialogDescription>
							Enter the researcher&apos;s first and last name.
						</DialogDescription>
					</DialogHeader>

					<form className='space-y-4' onSubmit={e => e.preventDefault()}>
						{/* First Name */}
						<div>
							<h2 className='text-sm font-medium'>First Name*</h2>
							<Input
								value={firstName}
								onChange={e => {
									setFirstName(e.target.value);
									// Clear error while typing
									if (errors.firstName)
										setErrors(prev => ({ ...prev, firstName: undefined }));
								}}
								onBlur={() => {
									// format and validate on blur
									const formatted = formatFirstName(firstName);
									setFirstName(formatted);
									const err = validateFirstName(formatted);
									setErrors(prev => ({ ...prev, firstName: err || undefined }));
								}}
								placeholder='Enter first name...'
								disabled={isSubmitting}
							/>
							{errors.firstName && (
								<p className='text-red-600 text-sm mt-1'>{errors.firstName}</p>
							)}
						</div>

						{/* Last Name */}
						<div>
							<h2 className='text-sm font-medium'>Last Name*</h2>
							<Input
								value={lastName}
								onChange={e => {
									setLastName(e.target.value);
									if (errors.lastName)
										setErrors(prev => ({ ...prev, lastName: undefined }));
								}}
								onBlur={() => {
									const formatted = formatLastName(lastName);
									setLastName(formatted);
									const err = validateLastName(formatted);
									setErrors(prev => ({ ...prev, lastName: err || undefined }));
								}}
								placeholder='Enter last name...'
								disabled={isSubmitting}
							/>
							{errors.lastName && (
								<p className='text-red-600 text-sm mt-1'>{errors.lastName}</p>
							)}
						</div>

						<DialogFooter>
							<DialogClose asChild>
								<Button
									onClick={() => {
										setFirstName('');
										setLastName('');
									}}
									disabled={isSubmitting}
									variant='ghost'>
									Cancel
								</Button>
							</DialogClose>

							<Button
								disabled={isSubmitting}
								onClick={handleAddResearcher}
								type='submit'
								variant='blue'>
								<Plus />
								{isSubmitting ? 'Adding...' : 'Add Researcher'}
							</Button>
						</DialogFooter>
					</form>
				</DialogContent>
			</Dialog>
		</div>
	);
}
