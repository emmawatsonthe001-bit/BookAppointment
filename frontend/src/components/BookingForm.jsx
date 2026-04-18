import React, {useState} from 'react'
import { API_BASE } from '../config'

export default function BookingForm(){
  const [name,setName] = useState('')
  const [dept,setDept] = useState('General')
  const [start,setStart] = useState('')
  const [message,setMessage] = useState(null)

  async function submit(e){
    e.preventDefault()
    const payload = { patientName:name, department:dept, start: new Date(start).toISOString(), durationMinutes:30 }
    const res = await fetch(`${API_BASE}/api/appointment`, {
      method:'POST', headers:{'Content-Type':'application/json'}, body:JSON.stringify(payload)
    })
    const data = await res.json()
    setMessage(JSON.stringify(data))
  }

  return (
    <form onSubmit={submit} style={{maxWidth:520}}>
      <div>
        <label>Patient name</label><br/>
        <input value={name} onChange={e=>setName(e.target.value)} required />
      </div>
      <div>
        <label>Department</label><br/>
        <input value={dept} onChange={e=>setDept(e.target.value)} />
      </div>
      <div>
        <label>Start (local)</label><br/>
        <input type="datetime-local" value={start} onChange={e=>setStart(e.target.value)} required />
      </div>
      <div style={{marginTop:10}}>
        <button type="submit">Book</button>
      </div>
      {message && <pre style={{marginTop:10}}>{message}</pre>}
    </form>
  )
}
