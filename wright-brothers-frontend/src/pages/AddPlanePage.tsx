import React, { useState } from 'react';

interface PlaneFormState {
  id: number;
  name: string;
  year: number;
  description: string;
  rangeInKm: number;
}

const initialFormState: PlaneFormState = {
  id: 0,
  name: '',
  year: new Date().getFullYear(),
  description: '',
  rangeInKm: 0,
};

function AddPlanePage() {
  const [formState, setFormState] = useState<PlaneFormState>(initialFormState);
  const [formErrors, setFormErrors] = useState<PlaneFormState>({
    id: 0,
    name: '',
    year: 0,
    description: '',
    rangeInKm: 0,
  });

  const validateForm = () => {
    const errors: PlaneFormState = { id: 0, name: '', year: 0, description: '', rangeInKm: 0 };
    let isValid = true;

    if (!formState.name) {
      errors.name = 'Name is required';
      isValid = false;
    }
    if (formState.year < 1900 || formState.year > new Date().getFullYear()) {
      errors.year = 'Year must be between 1900 and the current year';
      isValid = false;
    }
    if (!formState.description) {
      errors.description = 'Description is required';
      isValid = false;
    }
    if (formState.rangeInKm <= 0) {
      errors.rangeInKm = 'Range must be greater than 0';
      isValid = false;
    }

    setFormErrors(errors);
    return isValid;
  };

  const handleChange = (e: React.ChangeEvent<HTMLInputElement | HTMLTextAreaElement>) => {
    const { name, value } = e.target;
    setFormState({ ...formState, [name]: name === 'year' || name === 'rangeInKm' ? parseInt(value) : value });
  };

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    if (validateForm()) {
      console.log('Form is valid, submitted:', formState);
      // Placeholder for submit logic
    } else {
      console.log('Form is invalid:', formErrors);
    }
  };

  return (
    <div>
      <h1>Add New Plane</h1>
      <form onSubmit={handleSubmit}>
        <div>
          <label htmlFor="name">Name:</label>
          <input
            type="text"
            id="name"
            name="name"
            value={formState.name}
            onChange={handleChange}
            required
          />
          {formErrors.name && <div style={{ color: 'red' }}>{formErrors.name}</div>}
        </div>
        <div>
          <label htmlFor="year">Year:</label>
          <input
            type="number"
            id="year"
            name="year"
            value={formState.year}
            onChange={handleChange}
            required
          />
          {formErrors.year && <div style={{ color: 'red' }}>{formErrors.year}</div>}
        </div>
        <div>
          <label htmlFor="description">Description:</label>
          <textarea
            id="description"
            name="description"
            value={formState.description}
            onChange={handleChange}
            required
          />
          {formErrors.description && <div style={{ color: 'red' }}>{formErrors.description}</div>}
        </div>
        <div>
          <label htmlFor="rangeInKm">Range (in Km):</label>
          <input
            type="number"
            id="rangeInKm"
            name="rangeInKm"
            value={formState.rangeInKm}
            onChange={handleChange}
            required
          />
          {formErrors.rangeInKm && <div style={{ color: 'red' }}>{formErrors.rangeInKm}</div>}
        </div>
        <button type="submit">Submit</button>
      </form>
    </div>
  );
}

export default AddPlanePage;