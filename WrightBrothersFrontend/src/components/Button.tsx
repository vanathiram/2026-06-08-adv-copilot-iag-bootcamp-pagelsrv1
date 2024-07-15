import React from 'react';

type AddPlaneButtonProps = {
  onClick?: () => void;
  disabled?: boolean;
};

const AddPlaneButton: React.FC<AddPlaneButtonProps> = ({ onClick, disabled }) => {
  return (
    <button
      onClick={onClick}
      disabled={disabled}
      className={`flex items-center justify-center px-4 py-2 border border-transparent text-base font-medium rounded-md text-white bg-amber-500 hover:bg-amber-600 focus:outline-none focus:ring-2 focus:ring-offset-2 focus:ring-amber-500 ${
        disabled ? 'opacity-50 cursor-not-allowed' : 'shadow-md hover:shadow-lg'
      }`}
    >
      Add Plane
      <svg className="ml-2 -mr-1 h-5 w-5" fill="currentColor" viewBox="0 0 20 20" xmlns="http://www.w3.org/2000/svg">
        <path fillRule="evenodd" d="M10 5a1 1 0 011 1v3h3a1 1 0 110 2h-3v3a1 1 0 11-2 0v-3H6a1 1 0 110-2h3V6a1 1 0 011-1z" clipRule="evenodd" />
      </svg>
    </button>
  );
};

export default AddPlaneButton;