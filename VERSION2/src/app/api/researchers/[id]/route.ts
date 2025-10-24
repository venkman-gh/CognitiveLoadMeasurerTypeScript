import { NextRequest, NextResponse } from 'next/server';
import { researcherRepository } from '@/lib/database/repositories';

export async function GET(
    request: NextRequest,
    { params }: { params: Promise<{ id: string }> }
) {
    try {
        const { id } = await params;

        if (!id) {
            return NextResponse.json(
                { error: 'Researcher ID is required' },
                { status: 400 }
            );
        }

        const researcher = await researcherRepository.getByIdWithCounts(id);

        if (!researcher) {
            return NextResponse.json(
                { error: 'Researcher not found' },
                { status: 404 }
            );
        }

        return NextResponse.json(researcher, { status: 200 });
    } catch (error) {
        console.error('Error fetching researcher:', error);
        return NextResponse.json(
            { error: 'Internal server error' },
            { status: 500 }
        );
    }
}

export async function PATCH(
    request: NextRequest,
    { params }: { params: Promise<{ id: string }> }
) {
    try {
        const { id } = await params;
        const body = await request.json();
        const { firstName, lastName } = body;

        if (!id) {
            return NextResponse.json(
                { error: 'Researcher ID is required' },
                { status: 400 }
            );
        }

        // Check if researcher exists
        const existingResearcher = await researcherRepository.getById(id);
        if (!existingResearcher) {
            return NextResponse.json(
                { error: 'Researcher not found' },
                { status: 404 }
            );
        }

        // Validate fields if provided
        if (firstName !== undefined) {
            const trimmedFirstName = firstName.trim();
            if (trimmedFirstName.length === 0) {
                return NextResponse.json(
                    { error: 'First name cannot be empty' },
                    { status: 400 }
                );
            }
            if (trimmedFirstName.length > 100) {
                return NextResponse.json(
                    { error: 'First name must be 100 characters or less' },
                    { status: 400 }
                );
            }
        }

        if (lastName !== undefined) {
            const trimmedLastName = lastName.trim();
            if (trimmedLastName.length === 0) {
                return NextResponse.json(
                    { error: 'Last name cannot be empty' },
                    { status: 400 }
                );
            }
            if (trimmedLastName.length > 100) {
                return NextResponse.json(
                    { error: 'Last name must be 100 characters or less' },
                    { status: 400 }
                );
            }
        }

        // Update the researcher
        const updateData: Partial<{
            firstName: string;
            lastName: string;
        }> = {};
        if (firstName !== undefined) updateData.firstName = firstName.trim();
        if (lastName !== undefined) updateData.lastName = lastName.trim();

        await researcherRepository.update(id, updateData);

        // Fetch the updated researcher with counts
        const updatedResearcher = await researcherRepository.getByIdWithCounts(id);

        if (!updatedResearcher) {
            throw new Error('Failed to fetch updated researcher');
        }

        return NextResponse.json(updatedResearcher, { status: 200 });
    } catch (error) {
        console.error('Error updating researcher:', error);
        return NextResponse.json(
            { error: 'Internal server error' },
            { status: 500 }
        );
    }
}

export async function DELETE(
    request: NextRequest,
    { params }: { params: Promise<{ id: string }> }
) {
    try {
        const { id } = await params;

        if (!id) {
            return NextResponse.json(
                { error: 'Researcher ID is required' },
                { status: 400 }
            );
        }

        const success = await researcherRepository.delete(id);

        if (success) {
            return NextResponse.json({ success: true });
        } else {
            return NextResponse.json(
                { error: 'Failed to delete researcher' },
                { status: 404 }
            );
        }
    } catch (error) {
        console.error('Error deleting researcher:', error);
        return NextResponse.json(
            { error: 'Internal server error' },
            { status: 500 }
        );
    }
}