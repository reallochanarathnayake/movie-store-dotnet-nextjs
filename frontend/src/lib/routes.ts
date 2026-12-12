export const protectedRoutes = [
    "/dashboard"
];

export const isProtectedRoute = (pathname: string): boolean => {
    return protectedRoutes.some(
        (r) =>
            pathname === r ||
            pathname.startsWith(`${r}/`));
}
