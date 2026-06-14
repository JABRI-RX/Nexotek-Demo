import React, { useState } from 'react';
import { useNavigate } from 'react-router';
import type { LoginUserDTO, LoginResponse } from '../models/generictypes';
import api from '../services/api';
import { useAuth } from '../services/Auth/AuthContext';


const Login: React.FC = () => {
    const [email, setEmail] = useState<string>('');
    const [password, setPassword] = useState<string>('');
    const [error, setError] = useState<string>('');

    const { login } = useAuth();
    const navigate = useNavigate();

    const handleLogin = async (e: React.FormEvent<HTMLFormElement>) => {
        e.preventDefault()

        setError('');

        const payload: LoginUserDTO = { email, password };

        try {
            // POST mapping direct to your controller endpoint structure: api/Auth/login
            const response = await api.post<LoginResponse>('/Auth/login', payload);

            // Pass token + expiration object returned directly by your backend
            login(response.data);

            navigate('/users');


        } catch (err: any) {
            // Catch your 'return Unauthorized(new { message = "Invalid email or password." });'
            setError(err.response?.data?.message || 'Authentication request failed.(Server is Down)');

        }
    };

    return (
        <div style={{ padding: '40px', maxWidth: '320px', margin: '50px auto', fontFamily: 'sans-serif' }}>
            <h2>Nexotek Authentication</h2>
            <form onSubmit={handleLogin}>
                <div style={{ marginBottom: '15px' }}>
                    <label style={{ display: 'block', marginBottom: '5px' }}>Email Address</label>
                    <input
                        type="email"
                        value={email}
                        onChange={(e) => setEmail(e.target.value)}
                        required
                        style={{ width: '100%', padding: '8px' }}
                    />
                </div>
                <div style={{ marginBottom: '15px' }}>
                    <label style={{ display: 'block', marginBottom: '5px' }}>Password</label>
                    <input
                        type="password"
                        value={password}
                        onChange={(e) => setPassword(e.target.value)}
                        required
                        style={{ width: '100%', padding: '8px' }}
                    />
                </div>
                <button type="submit" style={{ padding: '10px 15px', cursor: 'pointer' }}>Sign In</button>
            </form>
            {error && <p style={{ color: 'red', marginTop: '15px' }}>{error}</p>}
        </div>
    );
};

export default Login;
