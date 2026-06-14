import React from 'react';

import { useAuth } from './AuthContext';
import { Navigate, Outlet } from 'react-router';

const ProtectedRoute: React.FC = () => {
    const { isAuthenticated } = useAuth();
    console.log(isAuthenticated)
    return isAuthenticated ? <Outlet /> : <Navigate to="/login" replace />;
};

export default ProtectedRoute;
