import { useState, useEffect } from 'react';
function PatientList() {
  const [patients, setPatients] = useState<{id: number, name: string}[]>([]);

  useEffect(() => {
    const patientData = [
      { id: 1, name: 'John' },
      { id: 2, name: 'Priya' },
      { id: 3, name: 'Rahul' }
    ];

    setPatients(patientData);
  }, []);
  return (
    <div>
      <h2>Patient List</h2>
      <ul>
        {patients.map((patient) => (
          <li key={patient.id}>{patient.name}</li>
        ))}
      </ul>
    </div>
  );
}

export default PatientList;