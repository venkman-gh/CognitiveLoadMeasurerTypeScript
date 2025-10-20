'use client';

import { useState } from 'react';
import { useRouter } from 'next/navigation';
import {
	Card,
	CardContent,
	CardDescription,
	CardHeader,
	CardTitle,
} from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Label } from '@/components/ui/label';
import { ArrowLeft, Plus } from 'lucide-react';
import Link from 'next/link';

export default function AddResearcherPage() {
	const router = useRouter();
	const [firstName, setFirstName] = useState('');
	const [lastName, setLastName] = useState('');
	const [isSubmitting, setIsSubmitting] = useState(false);
	const [errors, setErrors] = useState<{
		firstName?: string;
		lastName?: string;
		general?: string;
	}>({});

	const validateForm = () => {
		const newErrors: { firstName?: string; lastName?: string } = {};

		if (!firstName.trim()) {
			newErrors.firstName = 'First name is required';
		} else if (firstName.length > 100) {
			newErrors.firstName = 'First name must be 100 characters or less';
		}

		if (!lastName.trim()) {
			newErrors.lastName = 'Last name is required';
		} else if (lastName.length > 100) {
			newErrors.lastName = 'Last name must be 100 characters or less';
		}

		setErrors(newErrors);
		return Object.keys(newErrors).length === 0;
	};

	const handleSubmit = async (e: React.FormEvent) => {
		e.preventDefault();

		if (!validateForm()) {
			return;
		}

		setIsSubmitting(true);
		setErrors({});

		try {
			const response = await fetch('/api/researchers', {
				method: 'POST',
				headers: {
					'Content-Type': 'application/json',
				},
				body: JSON.stringify({
					firstName: firstName.trim(),
					lastName: lastName.trim(),
				}),
			});

			if (response.ok) {
				// Success - redirect to researchers page
				router.push('/researchers');
			} else {
				const errorData = await response.json();
				setErrors({
					general: errorData.error || 'Failed to create researcher',
				});
			}
		} catch (error) {
			console.error('Error creating researcher:', error);
			setErrors({ general: 'An error occurred while creating the researcher' });
		} finally {
			setIsSubmitting(false);
		}
	};

	return (
		<div className='space-y-6'>
			<div className='flex items-center justify-between'>
				<div>
					<div className='flex items-center space-x-2 mb-2'>
						<Link href='/researchers'>
							<Button variant='ghost' size='sm'>
								<ArrowLeft className='h-4 w-4 mr-1' />
								Back to Researchers
							</Button>
						</Link>
					</div>
					<h1 className='text-3xl font-bold tracking-tight'>Add Researcher</h1>
					<p className='text-muted-foreground'>
						Enter the researcher&apos;s first and last name.
					</p>
				</div>
			</div>

			<Card className='max-w-2xl'>
				<CardHeader>
					<CardTitle>Researcher Information</CardTitle>
					<CardDescription>
						Fill in the required information to add a new researcher.
					</CardDescription>
				</CardHeader>
				<CardContent>
					<form onSubmit={handleSubmit} className='space-y-4'>
						{errors.general && (
							<div className='text-red-600 text-sm bg-red-50 p-3 rounded'>
								{errors.general}
							</div>
						)}

						<div className='grid grid-cols-1 md:grid-cols-2 gap-4'>
							<div className='space-y-2'>
								<Label htmlFor='firstName'>First Name *</Label>
								<Input
									id='firstName'
									type='text'
									placeholder='Enter first name'
									value={firstName}
									onChange={e => setFirstName(e.target.value)}
									className={errors.firstName ? 'border-red-500' : ''}
									disabled={isSubmitting}
								/>
								{errors.firstName && (
									<p className='text-red-600 text-sm'>{errors.firstName}</p>
								)}
							</div>

							<div className='space-y-2'>
								<Label htmlFor='lastName'>Last Name *</Label>
								<Input
									id='lastName'
									type='text'
									placeholder='Enter last name'
									value={lastName}
									onChange={e => setLastName(e.target.value)}
									className={errors.lastName ? 'border-red-500' : ''}
									disabled={isSubmitting}
								/>
								{errors.lastName && (
									<p className='text-red-600 text-sm'>{errors.lastName}</p>
								)}
							</div>
						</div>

						<div className='flex justify-end space-x-2 pt-4'>
							<Link href='/researchers'>
								<Button type='button' variant='outline' disabled={isSubmitting}>
									Cancel
								</Button>
							</Link>
							<Button
								type='submit'
								disabled={isSubmitting}
								className='bg-blue-100 text-blue-800 hover:bg-blue-200 hover:text-blue-800'>
								{isSubmitting ? (
									<>
										<div className='h-4 w-4 animate-spin rounded-full border-2 border-blue-800 border-t-transparent mr-2' />
										Saving...
									</>
								) : (
									<>
										<Plus className='mr-2 h-4 w-4' />
										Save Researcher
									</>
								)}
							</Button>
						</div>
					</form>
				</CardContent>
			</Card>
		</div>
	);
}
