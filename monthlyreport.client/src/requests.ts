import {
    Entry,
    EntryFilter,
    ExportColumn,
    ExportType,
    NewEntry
} from "./interfaces";

import {
    saveBlob
} from "./utils";

const handleLogin = (response: Response) => {
    if (response.status === 401) {
        window.location.href = '/Identity/Account/Login';

        return false;
    }
    else if (response.status === 403) {
        window.location.href = '/Identity/Account/AccessDenied';

        return false;
    }

    return true;
};

export const getEntries = async (filter: EntryFilter): Promise<Entry[]> => {
    const query = new URLSearchParams();

    if (filter.task !== undefined) query.set('task', filter.task);
    if (filter.dateFrom && !Number.isNaN(filter.dateFrom.getTime())) query.set('dateFrom', filter.dateFrom.toISOString());
    if (filter.dateTo && !Number.isNaN(filter.dateTo.getTime())) query.set('dateTo', filter.dateTo.toISOString());
    if (filter.hoursFrom !== undefined) query.set('hoursFrom', String(filter.hoursFrom));
    if (filter.hoursTo !== undefined) query.set('hoursTo', String(filter.hoursTo));
    if (filter.sort?.property) query.set('sort.property', String(filter.sort.property));
    if (filter.sort?.direction) query.set('sort.direction', filter.sort.direction);

    const queryString = query.toString();
    const response = await fetch(`/api/entry${queryString ? `?${queryString}` : ''}`);

    return await response.json();
};

export const addEntry = (entry: NewEntry) =>
    fetch('/api/entry', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        },
        body: JSON.stringify(entry)
    });

export const deleteEntry = (id: number) =>
    fetch(`/api/entry/${id}`, {
        method: 'DELETE'
    });

export const exportData = async <T>(data: T[], columns: ExportColumn<T>[], propertiesToSkip: number, exportType: keyof typeof ExportType) => {
    const response = await fetch('/api/export', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        },
        body: JSON.stringify({
            data,
            columns,
            propertiesToSkip,
            exportType: ExportType[exportType]
        })
    });

    await saveBlob(response);
};

export const updateEntry = (entry: Entry) =>
    fetch('/api/entry', {
        method: 'PUT',
        headers: {
            'Content-Type': 'application/json'
        },
        body: JSON.stringify(entry)
    });

export const getUserName = async () => {
    const response = await fetch('/api/account/username');

    if (!handleLogin(response)) return undefined;

    return await response.text();
};

export const logout = async () => {
    await fetch('/Identity/Account/Logout', {
        method: 'POST'
    });

    window.location.href = '/';
}