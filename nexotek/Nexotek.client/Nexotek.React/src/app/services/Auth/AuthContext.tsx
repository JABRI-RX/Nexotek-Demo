import React, { createContext, useState, useEffect, useContext, type ReactNode } from 'react';
import type { AuthContextType, AuthUser, LoginResponse } from '../../models/generictypes';


const AuthContext = createContext<AuthContextType | null>(null);

export const AuthProvider: React.FC<{ children: ReactNode }> = ({ children }) => {
    const [token, setToken] = useState<string | null>(localStorage.getItem('token'));
    const [user, setUser] = useState<AuthUser | null>(null);

    useEffect(() => {
        if (token) {
            localStorage.setItem('token', token);

            try {
                // FIX: Extract index 1 (the middle payload section) before running replacement
                const tokenParts = token.split('.');
                if (tokenParts.length !== 3) throw new Error("Invalid token format");

                const base64Url = tokenParts[1];
                const base64 = base64Url.replace(/-/g, '+').replace(/_/g, '/');

                const jsonPayload = decodeURIComponent(
                    window.atob(base64)
                        .split('')
                        .map((c) => '%' + ('00' + c.charCodeAt(0).toString(16)).slice(-2))
                        .join('')
                );
                const parsed = JSON.parse(jsonPayload);

                setUser({
                    email: parsed["http://xmlsoap.org"] || parsed.email || 'User',
                    role: parsed["http://microsoft.com"] || parsed.role || 'User',
                });
            } catch (e) {
                console.error("Token structure validation error:", e);
                // If parsing fails, reset to prevent app crash loops
                localStorage.removeItem('token');
                localStorage.removeItem('token_expiration');
                setToken(null);
                setUser(null);
            }
        } else {
            localStorage.removeItem('token');
            localStorage.removeItem('token_expiration');
            setUser(null);
        }
    }, [token]);

    const login = (data: LoginResponse) => {

        localStorage.setItem('token_expiration', data.expiration);
        setToken(data.token); // Triggers the useEffect block above cleanly
    };

    const logout = () => {
        setToken(null);
    };

    return (
        <AuthContext.Provider value={{ token, user, login, logout, isAuthenticated: !!token }}>
            {children}
        </AuthContext.Provider>
    );
};

export const useAuth = (): AuthContextType => {
    const context = useContext(AuthContext);
    if (!context) throw new Error('useAuth must be called within an AuthProvider element structure.');
    return context;
};
