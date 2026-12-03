const baseUrl = "https://jsonplaceholder.typicode.com";

// Fetch all objects
export async function getAll<T>(
    resource: string
): Promise<T[]> {

    let response = await fetch(`${baseUrl}/${resource}`);

    if (!response.ok) {
        throw new Error("Failed to fetch data");
    }

    return await response.json();
}

// Fetch single object
export async function getById<T>(
    resource: string, id: number
): Promise<T> {

    let response = await fetch(`${baseUrl}/${resource}/${id}`);

    if (!response.ok) {
        throw new Error("Failed to fetch data");
    }

    return await response.json();
}