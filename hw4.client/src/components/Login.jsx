import { useState } from 'react';

export default function Login({ onSuccess, onRegister }) {
    const [login, setLogin] = useState('');
    const [password, setPassword] = useState('');
    const [error, setError] = useState('');

    const handleSubmit = async (e) => {
        e.preventDefault();
        const res = await fetch('/api/account/login', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ login, password })
        });
        if (res.ok) onSuccess(false);
        else {
            const data = await res.json();
            setError(data.error);
        }
    };

    const handleGuest = async () => {
        await fetch('/api/account/guest', { method: 'POST' });
        onSuccess(true);
    };

    return (
        <div>
            <h2>Login</h2>
            <form onSubmit={handleSubmit}>
                <input value={login} onChange={e => setLogin(e.target.value)} placeholder="Login" /><br />
                <input type="password" value={password} onChange={e => setPassword(e.target.value)} placeholder="Password" /><br />
                {error && <p style={{ color: 'red' }}>{error}</p>}
                <button type="submit">Login</button>
                <button type="button" onClick={onRegister}>Register</button>
                <button type="button" onClick={handleGuest}>Enter as Guest</button>
            </form>
        </div>
    );
}