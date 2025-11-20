import React, { useState } from 'react';
import axios from 'axios';
import Login from './components/Login';

export default function App() {
  const [token, setToken] = useState(null);
  const [employees, setEmployees] = useState([]);

  const handleLogin = async (creds) => {
    const res = await axios.post('/api/auth/login', creds);
    setToken(res.data.token);
  };

  const fetchEmployees = async () => {
    const res = await axios.get('/api/employees', {
      headers: { Authorization: `Bearer ${token}` }
    });
    setEmployees(res.data);
  };

  return (
    <div style={{padding:20}}>
      <h2>Secure Employee Portal (Demo)</h2>
      {!token ? (
        <Login onLogin={handleLogin} />
      ) : (
        <>
          <button onClick={fetchEmployees}>Load Employees</button>
          <ul>
            {employees.map(e => <li key={e.id}>{e.fullName} — {e.department} — {e.title}</li>)}
          </ul>
        </>
      )}
    </div>
  );
}
