import { useEffect, useState } from 'react';

const API = '/api/tasks'; // Nginx proxyea al servicio API

export default function App() {
  const [tasks, setTasks] = useState([]);
  const [title, setTitle] = useState('');
  const [desc, setDesc]   = useState('');
  const [error, setError] = useState('');

  async function load() {
    setError('');
    try {
      const r = await fetch(API);
      if (!r.ok) throw new Error(`GET ${r.status}`);
      setTasks(await r.json());
    } catch (e) { console.error(e); setError('No se pudo cargar.'); }
  }

  async function createTask(e) {
    e.preventDefault();
    try {
      const r = await fetch(API, {
        method: 'POST',
        headers: { 'Content-Type':'application/json' },
        body: JSON.stringify({ title, description: desc, done:false })
      });
      if (!r.ok) throw new Error(`POST ${r.status}`);
      setTitle(''); setDesc(''); await load();
    } catch (e) { console.error(e); setError('No se pudo crear.'); }
  }

  async function toggleDone(id, done) {
    try {
      const r = await fetch(`${API}/${id}`, {
        method: 'PUT',
        headers: { 'Content-Type':'application/json' },
        body: JSON.stringify({ done: !done })
      });
      if (!r.ok) throw new Error(`PUT ${r.status}`);
      await load();
    } catch (e) { console.error(e); setError('No se pudo actualizar.'); }
  }

  async function remove(id) {
    try {
      const r = await fetch(`${API}/${id}`, { method: 'DELETE' });
      if (!r.ok) throw new Error(`DELETE ${r.status}`);
      await load();
    } catch (e) { console.error(e); setError('No se pudo borrar.'); }
  }

  useEffect(() => { load(); }, []);

  return (
    <div style={{ maxWidth: 720, margin: '24px auto' }}>
      <h1>Tareas (Vite + .NET + Mongo)</h1>

      <form onSubmit={createTask} style={{ display:'flex', gap:8, marginBottom:16 }}>
        <input placeholder="Título" value={title} onChange={e=>setTitle(e.target.value)} required style={{ flex:1 }}/>
        <input placeholder="Descripción" value={desc} onChange={e=>setDesc(e.target.value)} style={{ flex:2 }}/>
        <button type="submit">Agregar</button>
      </form>

      {error && <div style={{ color:'crimson', marginBottom:12 }}>{error}</div>}
      {tasks.length === 0 && !error && <p>Aún no hay tareas.</p>}

      <ul style={{ listStyle:'none', padding:0 }}>
        {tasks.map(t => (
          <li key={t.id} style={{ display:'flex', alignItems:'center', gap:8, padding:'8px 0', borderBottom:'1px solid #eee' }}>
            <input type="checkbox" checked={t.done} onChange={()=>toggleDone(t.id, t.done)} />
            <div style={{ flex:1 }}>
              <div style={{ fontWeight:600 }}>{t.title}</div>
              <div style={{ color:'#555' }}>{t.description}</div>
            </div>
            <small style={{ color:'#888' }}>{new Date(t.createdAt).toLocaleString()}</small>
            <button onClick={()=>remove(t.id)} style={{ marginLeft:8 }}>Eliminar</button>
          </li>
        ))}
      </ul>
    </div>
  );
}
