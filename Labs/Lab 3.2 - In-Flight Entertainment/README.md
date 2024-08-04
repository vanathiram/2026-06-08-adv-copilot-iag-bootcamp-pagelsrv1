# Challenge 2 - In-Flight Entertainment: Creating new interactive components

Besides the style changes, there is also a feature proposed for adding new planes to the application. The UX Designers have provided multiple images of different states of the button to be used for adding new planes to the application. The images show the default, active, hover, and disabled state of the button. When clicking the button, a pop-up should appear with a form to add a new plane.

## Learning objectives

- Generate components by describing to GitHub Copilot how they should look and behave

- Achieve a task by breaking it down into smaller tasks and solving them one by one

## Task 0: Aerial Surveillance

This workshop is focused on learning how to use GitHub Copilot. If you are new to coding or the technology stack, start by exploring the project to understand its structure and components, as outlined in this task. If you already know how to approach the problem by yourself, you can skip this task and move to the next one.

//TODO, refer back to the module and add the actual task with some hints and expert solution


## Task 1: Create an interactive button

Use GitHub Copilot to create an Add Plane button component with different states provided by the UX Designers:

- Button text is "Add Plane"
- To the right of the text is a plus icon
- Use a dark amber color palette
- The background color turns darker when active
- The button is elevated when hovered
- The button is grayed out when disabled and not interactable
- The button should navigate to the /add-plane route when clicked

The UX Designed also provided the following images of the look and feel of the button:

**Default State**

//TODO
<img src="../Images/Frontend-Button-Default.png" width="200">

**Active State**

//TODO
<img src="../Images/Frontend-Button-Active.png" width="200">

**Hover State**

//TODO
<img src="../Images/Frontend-Button-Hover.png" width="200">

**Disabled State**

//TODO
<img src="../Images/Frontend-Button-Disabled.png" width="200">

<br/>

---

<br/>

**Hints**

Below you can find hints that can help you to solve the task at hand.

<details>
  <summary>Click to open Hint 1</summary>

- Ask GitHub Copilot to create a button component with the different states provided by the UX Designers

</details>

<br/>

<details>
  <summary>Click to open Hint 2</summary>

- Make sure to use `@workspace` to make GitHub Copilot understand that it should generate a button component that matches the frontend project structure.

- Copy the description of the button component with the different states provided by the UX Designers and paste it in the GitHub Copilot chat.

</details>

<br/>

<details>
  <summary>Click to open Hint 3</summary>

- Ask GitHub Copilot to add the button component to the homepage of the application

</details>

<br/>

<details>
  <summary>Click to open Hint 4</summary>

- Make sure to run the frontend application and check if the button component is displayed correctly.

- Hover over the button to check if the button is elevated when hovered

- Make the button disabled and check if the button is grayed out and not interactable

</details>

<br/>

---

<br/>

**Expert solution**

Below you can find the solution to the task. The expert solution is a step-by-step guide on how the expert would solve the task.

<details>
  <summary>Click to open Expert Solution</summary>

- Open GitHub Copilot Chat and insert the following prompt:

  ```
  @workspace create an Add Plane button component with different states provided by the UX Designers:

  - Button text is "Add Plane"
  - To the right of the text is a plus icon
  - Use a dark amber color palette
  - The background color turns darker when active
  - The button is elevated when hovered
  - The button is grayed out when disabled and not interactable
  - The button should navigate to the /add-plane route when clicked
  ```

- GitHub Copilot will suggest to create a button component with the different states provided by the UX Designers:

  ```tsx
  import React from "react";
  import { useNavigate } from "react-router-dom";

  type AddPlaneButtonProps = {
    disabled?: boolean;
  };

  const AddPlaneButton: React.FC<AddPlaneButtonProps> = ({
    disabled = false,
  }) => {
    const navigate = useNavigate();

    const handleClick = () => {
      navigate("/add-plane");
    };

    return (
      <button
        onClick={handleClick}
        disabled={disabled}
        className={`flex items-center justify-center px-4 py-2 bg-amber-700 text-white font-medium text-sm leading-5 rounded-md transition duration-150 ease-in-out
          ${
            disabled
              ? "bg-gray-400 cursor-not-allowed"
              : "hover:bg-amber-800 active:bg-amber-900 hover:shadow-lg"
          }`}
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
  ```

- Create a new file `AddPlaneButton.tsx` in the `wright-brothers-frontend/src/components` folder and paste the generated code

- Open the `HomePage.tsx` component and import the `AddPlaneButton` component

  ```tsx
  import Banner from "../components/Banner";
  import PlaneList from "../components/PlaneList";
  import PageContent from "../components/PageContent";
  import AddPlaneButton from "../components/AddPlaneButton";

  function HomePage() {
    const planes = [
      { id: 1, name: "Local Plane 1" },
      { id: 2, name: "Local Plane 2" },
    ];

    return (
      <div>
        <Banner />
        <PageContent>
          <AddPlaneButton />
          <PlaneList planes={planes} />
        </PageContent>
      </div>
    );
  }

  export default HomePage;
  ```

- Open the browser and check if the button component is displayed correctly

- Hover over the button to check if the button is elevated when hovered

- Make the button disabled and check if the button is grayed out and not interactable

  ```tsx
  <AddPlaneButton disabled />
  ```

</details>

<br/>

---

<br/>

## Task 2: Create Add Plane Page

- Create a new page for adding a new plane to the application.
- The page should contain a form to add a new plane.
- The form should contain validation and the user should be able to submit the form.
- The form should not submit yet as the backend is not implemented yet.
- The page should be styled to match the design of the application.

//TODO: Optionally: Style the form to match the design of the application???

<br/>

---

<br/>

**Hints**

Below you can find hints that can help you to solve the task at hand.

<details>
  <summary>Click to open Hint 1</summary>

- This single task is too much to ask GitHub Copilot to generate in one go. Break it down into smaller tasks and solve them one by one.

- First, ask GitHub Copilot to create a new empty page for adding a new plane and make it accessible via the /add-plane route

</details>

<br/>

<details>
  <summary>Click to open Hint 2</summary>

- Follow the instructions of GitHub Copilot to create the new page accessible via the /add-plane route

- Make sure to run the frontend application and check if the new page is accessible via the /add-plane route

</details>

<br/>

<details>
  <summary>Click to open Hint 3</summary>

- After adding the empty page, ask GitHub Copilot to create a form in the add plane page. The form fields are based on the plane model. Also include validation and submit button. Also tell Copilot that there should be no submit yet as we don't have the backend yet.

</details>

<br/>

<details>
  <summary>Click to open Hint 4</summary>

- Validate the form by filling in the form fields and check if the validation works as expected

- Lastly, style the form to match the design of one of the components e.g. the `PlaneList.tsx` or `AddPlaneButton.tsx` component

</details>

<br/>

---

<br/>

**Expert solution**

Below you can find the solution to the task. The expert solution is a step-by-step guide on how the expert would solve the task.

<details>
  <summary>Click to open Expert Solution</summary>

- Open GitHub Copilot Chat and insert the following prompt:

  ```
  @workspace create a new empty page for adding a new plane and make it accessible via the /add-plane route
  ```

- GitHub Copilot will provide a step-by-step guide on how to create the new page accessible via the /add-plane route:

  1. Create the New Page Component: Create a new file named AddPlanePage.tsx in the wright-brothers-frontend/src/pages/ directory. This file will contain the component for the new page.

  2. Implement the AddPlanePage Component: In the AddPlanePage.tsx file, implement the basic structure of the page component.

     ```tsx
     // File: wright-brothers-frontend/src/pages/AddPlanePage.tsx

     import React from "react";

     function AddPlanePage() {
       return (
         <div>
           <h1>Add New Plane</h1>
           {/* Add form and necessary components here */}
         </div>
       );
     }

     export default AddPlanePage;
     ```

     3. Update the App Component to Include the New Route: Modify the App.tsx file to include a new route for the /add-plane path that renders the AddPlanePage component.

     ```tsx
     // Update in App.tsx

     import { BrowserRouter as Router, Routes, Route } from "react-router-dom";
     import HomePage from "./pages/HomePage";
     import PlaneDetail from "./pages/PlaneDetail";
     import AddPlanePage from "./pages/AddPlanePage"; // Import the new page component

     function App() {
       return (
         <Router>
           <Routes>
             <Route path="/" element={<HomePage />} />
             <Route path="/planes/:planeId" element={<PlaneDetail />} />
             <Route path="/add-plane" element={<AddPlanePage />} />{" "}
             {/* Add this line */}
           </Routes>
         </Router>
       );
     }

     export default App;
     ```

- Now, run the frontend application and navigate to the /add-plane route to check if the new page is accessible via the /add-plane route

- Ask GitHub Copilot to create a form in the add plane page. The form fields are based on the plane model. Also include validation and submit button

  ```
  @workspace create a form in the add plane page. The form fieldsare based #file:plane.ts model. Also include validation andsubmit button. There should be submit yet as we don't have thebackend yet.
  ```

- Make sure to reference `#file:plane.ts` in the prompt. This tells GitHub Copilot to use the plane model defined in the plane.ts file to generate the form fields.

- GitHub Copilot will suggest to create a form in the `AddPlanePage.tsx` file based on the plane model:

  ```tsx
  import React, { useState } from "react";

  interface PlaneFormState {
    id: number;
    name: string;
    year: number;
    description: string;
    rangeInKm: number;
  }

  const initialFormState: PlaneFormState = {
    id: 0,
    name: "",
    year: new Date().getFullYear(),
    description: "",
    rangeInKm: 0,
  };

  function AddPlanePage() {
    const [formState, setFormState] =
      useState<PlaneFormState>(initialFormState);
    const [formErrors, setFormErrors] = useState<PlaneFormState>({
      id: 0,
      name: "",
      year: 0,
      description: "",
      rangeInKm: 0,
    });

    const validateForm = () => {
      const errors: PlaneFormState = {
        id: 0,
        name: "",
        year: 0,
        description: "",
        rangeInKm: 0,
      };
      let isValid = true;

      if (!formState.name) {
        errors.name = "Name is required";
        isValid = false;
      }
      if (formState.year < 1900 || formState.year > new Date().getFullYear()) {
        errors.year = "Year must be between 1900 and the current year";
        isValid = false;
      }
      if (!formState.description) {
        errors.description = "Description is required";
        isValid = false;
      }
      if (formState.rangeInKm <= 0) {
        errors.rangeInKm = "Range must be greater than 0";
        isValid = false;
      }

      setFormErrors(errors);
      return isValid;
    };

    const handleChange = (
      e: React.ChangeEvent<HTMLInputElement | HTMLTextAreaElement>
    ) => {
      const { name, value } = e.target;
      setFormState({
        ...formState,
        [name]:
          name === "year" || name === "rangeInKm" ? parseInt(value) : value,
      });
    };

    const handleSubmit = (e: React.FormEvent) => {
      e.preventDefault();
      if (validateForm()) {
        console.log("Form is valid, submitted:", formState);
        // Placeholder for submit logic
      } else {
        console.log("Form is invalid:", formErrors);
      }
    };

    return (
      <div>
        <h1>Add New Plane</h1>
        <form onSubmit={handleSubmit}>
          {/* Form fields */}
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
            {formErrors.name && (
              <div style={{ color: "red" }}>{formErrors.name}</div>
            )}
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
            {formErrors.year && (
              <div style={{ color: "red" }}>{formErrors.year}</div>
            )}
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
            {formErrors.description && (
              <div style={{ color: "red" }}>{formErrors.description}</div>
            )}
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
            {formErrors.rangeInKm && (
              <div style={{ color: "red" }}>{formErrors.rangeInKm}</div>
            )}
          </div>
          <button type="submit">Submit</button>
        </form>
      </div>
    );
  }

  export default AddPlanePage;
  ```

- Replace the content of the `AddPlanePage.tsx` file with the generated code

- Run the frontend application and navigate to the /add-plane route to check if the new page is accessible via the /add-plane route

- Check if the form is displayed correctly and if the validation works as expected by filling in the form fields

- Lastly, style the form to match the design of the `PlaneList.tsx` component

  ```
  @workspace give me the styled html for the the add plane form to match the design of the #file:PlaneList.tsx component
  ```

- Sometimes Copilot does not generate the complete form. In that case, try to ask Copilot to generate the form again.

- GitHub Copilot will suggest to style the form to match the design of the `PlaneList.tsx` component:

  ```tsx
  function AddPlanePage() {
    // Form state and validation logic
    return (
      <div className="flex flex-col items-center p-8 bg-amber-100 rounded-lg shadow-lg">
        <h1 className="text-amber-900 text-2xl leading-6 font-serif mb-4">
          Add New Plane
        </h1>
        <form onSubmit={handleSubmit} className="w-full max-w-lg">
          <div className="mb-4">
            <label htmlFor="name" className="block text-amber-900 font-serif">
              Name:
            </label>
            <input
              type="text"
              id="name"
              name="name"
              value={formState.name}
              onChange={handleChange}
              required
              className="mt-1 p-2 w-full rounded-md border-amber-200"
            />
            {formErrors.name && (
              <div style={{ color: "red" }}>{formErrors.name}</div>
            )}
          </div>
          <div className="mb-4">
            <label htmlFor="year" className="block text-amber-900 font-serif">
              Year:
            </label>
            <input
              type="number"
              id="year"
              name="year"
              value={formState.year}
              onChange={handleChange}
              required
              className="mt-1 p-2 w-full rounded-md border-amber-200"
            />
            {formErrors.year && (
              <div style={{ color: "red" }}>{formErrors.year}</div>
            )}
          </div>
          <div className="mb-4">
            <label
              htmlFor="description"
              className="block text-amber-900 font-serif"
            >
              Description:
            </label>
            <textarea
              id="description"
              name="description"
              value={formState.description}
              onChange={handleChange}
              required
              className="mt-1 p-2 w-full rounded-md border-amber-200"
            />
            {formErrors.description && (
              <div style={{ color: "red" }}>{formErrors.description}</div>
            )}
          </div>
          <div className="mb-4">
            <label
              htmlFor="rangeInKm"
              className="block text-amber-900 font-serif"
            >
              Range (in Km):
            </label>
            <input
              type="number"
              id="rangeInKm"
              name="rangeInKm"
              value={formState.rangeInKm}
              onChange={handleChange}
              required
              className="mt-1 p-2 w-full rounded-md border-amber-200"
            />
            {formErrors.rangeInKm && (
              <div style={{ color: "red" }}>{formErrors.rangeInKm}</div>
            )}
          </div>
          <button
            type="submit"
            className="px-4 py-2 bg-amber-900 text-white rounded-md hover:bg-amber-800"
          >
            Submit
          </button>
        </form>
      </div>
    );
  }
  ```

</details>

<br/>

---

<br/>

## Optional - Bonus Tasks

> [!CAUTION]
> Please be aware that this challenge does not include guardrails or provided solutions. You are encouraged to navigate and solve the tasks independently, which will help enhance your problem-solving skills and deepen your understanding of the frameworks and technologies involved.

1. Add a new feature to the frontend application that allows users to delete a plane from the application

2. Add a new feature to the frontend application that allows users to edit a plane in the application

3. Add a new feature to the frontend application that allows users to view the details of a plane

4. Any other features you would like to add to the frontend application

<br/>

### Congratulations you've made it to the end! &#9992;

#### And with that, you've now concluded this module. We hope you enjoyed it! &#x1F60A;
