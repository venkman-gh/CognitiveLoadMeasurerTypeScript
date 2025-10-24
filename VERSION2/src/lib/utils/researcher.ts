export function formatFirstName(name: string): string {
    if (!name) return '';
    name = name.trim();

    const symbols = [' ', '-', "'", '’'];
    let result = '';
    let capitalizeNext = true;

    for (const char of name) {
        if (symbols.includes(char)) {
            result += char;
            capitalizeNext = true;
        } else {
            result += capitalizeNext ? char.toUpperCase() : char.toLowerCase();
            capitalizeNext = false;
        }
    }

    return result;
}

export function formatLastName(name: string): string {
    if (!name) return '';
    name = name.trim();
    const symbols = ['-', "'", '’'];
    let result = '';

    const parts = name.split(' ');
    const lastIndex = parts.length - 1;

    parts.forEach((part, index) => {
        if (index > 0) result += ' ';

        let capitalizeNext = index === lastIndex;

        for (let i = 0; i < part.length; i++) {
            const char = part[i];

            if (symbols.includes(char)) {
                result += char;
                capitalizeNext = true;
            } else {
                if (capitalizeNext) {
                    result += char.toUpperCase();
                } else if (index === lastIndex) {
                    result += char.toLowerCase();
                } else {
                    result += char;
                }
                capitalizeNext = false;
            }
        }
    });

    return result;
}

export function validateFirstName(name: string): string | null {
    const trimmed = (name ?? '').trim();

    if (!trimmed) return `First name is required`;
    if (trimmed.length > 100) return `First name must be 100 characters or less`;

    const validChars = /^[A-Za-z]+(?:[’']?[A-Za-z]+)*(?:-[A-Za-z]+(?:[’']?[A-Za-z]+)*)*$/;
    const onlySymbols = /^[-'’]+$/;
    const invalidSequences = /(^[-'’]|[-'’]$|--|''|’’)/;

    if (!validChars.test(trimmed) || onlySymbols.test(trimmed) || invalidSequences.test(trimmed)) {
        return `First name contains invalid characters`;
    }

    return null;
}

export function validateLastName(name: string): string | null {
    const trimmed = (name ?? '').trim();

    if (!trimmed) return `Last name is required`;
    if (trimmed.length > 100) return `Last name must be 100 characters or less`;

    const validChars = /^[A-Za-z]$|^[A-Za-z]+(?:[’']?[A-Za-z]+)*(?:[- ]+[A-Za-z]+(?:[’']?[A-Za-z]+)*)*$/;
    const onlySymbols = /^[-'’ ]+$/;
    const invalidSequences = /(^[-'’ ]|[-'’ ]$|--| |''|’’|- | -|'-|' )/;

    if (!validChars.test(trimmed) || onlySymbols.test(trimmed) || invalidSequences.test(trimmed)) {
        return `Last name contains invalid characters`;
    }

    return null;
}

export function validateFormFields(firstName: string, lastName: string) {
    const errors: { firstName?: string; lastName?: string } = {};

    const firstError = validateFirstName(firstName);
    if (firstError) errors.firstName = firstError;

    const lastError = validateLastName(lastName);
    if (lastError) errors.lastName = lastError;

    return errors;
}
