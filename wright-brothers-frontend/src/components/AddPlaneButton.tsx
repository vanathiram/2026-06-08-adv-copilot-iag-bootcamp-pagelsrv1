import React from 'react';
import { useNavigate } from 'react-router-dom';

type AddPlaneButtonProps = {
  disabled?: boolean;
};

const AddPlaneButton: React.FC<AddPlaneButtonProps> = ({ disabled = false }) => {
  const navigate = useNavigate();

  const handleClick = () => {
    navigate('/add-plane');
  };

  return (
    <button
      onClick={handleClick}
      disabled={disabled}
      className={`flex items-center justify-center px-4 py-2 bg-amber-700 text-white font-medium text-sm leading-5 rounded-md transition duration-150 ease-in-out
        ${disabled ? 'bg-gray-400 cursor-not-allowed' : 'hover:bg-amber-800 active:bg-amber-900 hover:shadow-lg'}`}
    >
      Add Plane
      <svg
        className="ml-2 -mr-1 w-4 h-4"
        fill="currentColor"
        viewBox="0 0 20 20"
        xmlns="http://www.w3.org/2000/svg"
      >
        <path
          fillRule="evenodd"
          d="M10 5a1 1 0 011 1v3h3a1 1 0 110 2h-3v3a1 1 0 11-2 0v-3H6a1 1 0 110-2h3V6a1 1 0 011-1z"
          clipRule="evenodd"
        />
      </svg>
    </button>
  );
};

export default AddPlaneButton;