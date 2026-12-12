interface ActionRequestType {
    endpoint: string,
    options?: RequestInit,
    errorMessage: string
}

interface ActionResponse<T> {
  data: T | null;
  statusCode: number;
  isError?: boolean;
  error?: string;
}

const API_BASE_URL = `${process.env.NEXT_PUBLIC_APP_URL}/api/backend`;

export async function actionRequest<T>({
    endpoint,
    options,
    errorMessage = "Failed to fetch data"
}: ActionRequestType): Promise<ActionResponse<T>> {
    try {
        // send the http request
        const response = await fetch(
            `${API_BASE_URL}${endpoint}`,
            options
        );

        // extract the response status code
        const statusCode = response.status;

        // if error occured return error response
        if (!response.ok) {
            return {
                data: null,
                isError: true,
                error: errorMessage,
                statusCode
            };
        }

        // extract response data
        const data = await response.json();

        return {
            data,
            statusCode
        };
    } catch (error: any) {
        // return unknown errors
        return {
            data: null,
            isError: true,
            error: error.message || "Unknown error",
            statusCode: 500
        };
    }
}
