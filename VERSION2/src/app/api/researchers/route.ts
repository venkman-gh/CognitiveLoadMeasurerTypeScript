import { NextRequest, NextResponse } from 'next/server';
import { researcherRepository } from '@/lib/database/repositories';

export async function POST(request: NextRequest) {
    try {
        const body = await request.json();
        const { firstName, lastName } = body;

        // Validate required fields
        if (!firstName || !lastName) {
            return NextResponse.json(
                { error: 'First name and last name are required' },
                { status: 400 }
            );
        }

        // Validate field lengths and format
        if (firstName.trim().length === 0 || lastName.trim().length === 0) {
            return NextResponse.json(
                { error: 'First name and last name cannot be empty' },
                { status: 400 }
            );
        }

        if (firstName.length > 100 || lastName.length > 100) {
            return NextResponse.json(
                { error: 'Names must be 100 characters or less' },
                { status: 400 }
            );
        }

        // Create the researcher
        const newResearcherId = await researcherRepository.create({
            firstName: firstName.trim(),
            lastName: lastName.trim(),
        });

        return NextResponse.json(newResearcherId, { status: 201 });
    } catch (error) {
        console.error('Error creating researcher:', error);
        return NextResponse.json(
            { error: 'Internal server error' },
            { status: 500 }
        );
    }
}