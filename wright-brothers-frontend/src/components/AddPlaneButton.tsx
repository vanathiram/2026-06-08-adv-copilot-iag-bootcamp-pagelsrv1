import React from "react";
import { useNavigate } from "react-router-dom";

type AddPlaneButtonProps = {
  disabled?: boolean;
};

const AddPlaneButton: React.FC<AddPlaneButtonProps> = ({ disabled }) => {
  const navigate = useNavigate();

  const handleClick = () => {
    if (!disabled) {
      navigate("/add-plane");
    }
  };

  return (
    <button
      onClick={handleClick}
      disabled={disabled}
      className={`flex items-center justify-center px-4 py-2 rounded-lg shadow-md transition-all duration-200 ${
        disabled
          ? "bg-amber-300 text-amber-500 cursor-not-allowed"
          : "bg-amber-600 text-amber-100 hover:bg-amber-700 active:bg-amber-800 hover:shadow-lg"
      }`}
      aria-disabled={disabled}
      aria-label="Add Plane"
    >
      <span className="mr-2">Add Plane</span>
      <svg
        xmlns="http://www.w3.org/2000/svg"
        className="h-5 w-5"
        viewBox="0 0 20 20"
        fill="currentColor"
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