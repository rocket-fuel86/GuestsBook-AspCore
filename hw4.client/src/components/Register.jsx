import { useState } from 'react';

export default function Register({ onSuccess, onLogin }) {
    const [form, setForm] = useState({ firstName: '', lastName: '', login: '', password: '' });
    const [error, setError] = useState('');

    const handleChange = e => setForm({ ...form, [e.target.name]: e.target.value });

    const handleSubmit = async (e) => {
        e.preventDefault();
        const res = await fetch('/api/account/register', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(form)
        });
        if (res.ok) onSuccess();
        else {
            const data = await res.json();
            setError(data.error);
        }
    };

    return (
        <div>
            <h2>Register</h2>
            <form onSubmit={handleSubmit}>
                <input name="firstName" value={form.firstName} onChange={handleChange} placeholder="First Name" /><br />
                <input name="lastName" value={form.lastName} onChange={handleChange} placeholder="Last Name" /><br />
                <input name="login" value={form.login} onChange={handleChange} placeholder="Login" /><br />
                <input type="password" name="password" value={form.password} onChange={handleChange} placeholder="Password" /><br />
                {error && <p style={{ color: 'red' }}>{error}</p>}
                <button type="submit">Register</button>
                <button type="button" onClick={onLogin}>Back to Login</button>
            </form>
        </div>
    );
}