
import { BrowserRouter, Navigate, Route, Routes } from 'react-router'
import './App.css'
import Users from './app/pages/Users';
import Home from './app/componenets/layout/Home';
import { AuthProvider } from './app/services/Auth/AuthContext';
import ProtectedRoute from './app/services/Auth/ProcterRoutes';
import Login from './app/pages/login';

function App() {


  return (
    <AuthProvider>
      <BrowserRouter>
        <Routes>
          {/* Unprotected Form UI */}
          <Route path="/login" element={<Login />} />

          {/* Verification Guardrail */}

          <Route element={<ProtectedRoute />}>
            <Route element={<Home />}>
              <Route path="/users" element={<Users />} />

            </Route>
          </Route>

          {/* Root Redirect matching state */}
          <Route path="*" element={<Navigate to="/login" replace />} />
        </Routes>
      </BrowserRouter>
    </AuthProvider>
  );
}

export default App
