import React from "react";

// Newsletter sign-up isn't built yet (no API for it), so the form is shown
// disabled with "coming soon" rather than accepting emails it can't use.
const NewsLetter = () => {
  return (
    <div className="flex flex-col items-center justify-center text-center space-y-2 pt-8 pb-14">
      <h1 className="md:text-4xl text-2xl font-medium">
        New arrivals and deals, first
      </h1>
      <p className="md:text-base text-gray-500/80 pb-8">
        The TechMart newsletter is coming soon: new laptops, audio gear and
        cameras as they land, plus price drops on the gear you&apos;re watching.
      </p>
      <div className="flex items-center justify-between max-w-2xl w-full md:h-14 h-12">
        <input
          className="border border-gray-500/30 rounded-md h-full border-r-0 outline-none w-full rounded-r-none px-3 text-gray-500 bg-gray-50 cursor-not-allowed"
          type="email"
          placeholder="Newsletter sign-up coming soon"
          aria-label="Email address (newsletter coming soon)"
          disabled
        />
        <button
          className="md:px-12 px-8 h-full text-white bg-orange-600/50 rounded-md rounded-l-none cursor-not-allowed"
          disabled
        >
          Coming soon
        </button>
      </div>
    </div>
  );
};

export default NewsLetter;
