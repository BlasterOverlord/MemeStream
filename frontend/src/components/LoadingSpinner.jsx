import React from "react";

export const LoadingSpinner = ({ size = "md", label = "Loading" }) => (
  <progress
    className={`loading-spinner loading-spinner-${size}`}
    aria-label={label}
    aria-valuetext={label}
  />
);

export default LoadingSpinner;
