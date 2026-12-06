import React, { useEffect, useState } from "react";
import api from "../utils/axios.js";
import { useContext } from "react";
import { VerifyContext } from "../../context/create_verify_context.jsx";
import { useNavigate } from "react-router-dom";
import ImageUpload from "./ImageUpload";
import LoadingSpinner from "./LoadingSpinner";
import { useQueryClient } from "@tanstack/react-query";
import { enhancedFeedKeys } from "../hooks/useEnhancedFeed";
import { feedKeys } from "../hooks/useFeedQuery";

export const Post = ({ onSuccess }) => {
  const { isVerified, loading } = useContext(VerifyContext);
  const queryClient = useQueryClient();
  const navigate = useNavigate();
  const [FormData, setFormData] = useState({
    content: "",
    image: "",
  });
  const [uploadedImageData, setUploadedImageData] = useState(null);
  const [memeCheckResult, setMemeCheckResult] = useState(null);
  const [isCheckingMeme, setIsCheckingMeme] = useState(false);
  const [postStatus, setPostStatus] = useState("");
  const [postStatusType, setPostStatusType] = useState("info");
  const [isSubmitting, setIsSubmitting] = useState(false);

  useEffect(() => {
    if (!isVerified && !loading) {
      navigate("/auth");
    }
  }, [isVerified, loading, navigate]);

  const handleMemeCheck = async () => {
    if (!FormData.content.trim() && !FormData.image.trim()) {
      setPostStatus("Bruh, at least give me something to work with! 🤷‍♂️");
      setPostStatusType("error");
      return;
    }

    setIsCheckingMeme(true);
    setPostStatus("Running the meme detector... *robot noises* 🤖");
    setPostStatusType("info");

    try {
      const response = await api.post("/Post/check-meme", FormData, {
        headers: {
          "Content-Type": "application/json",
          Authorization: `Bearer ${localStorage.getItem("token")}`,
        },
      });

      setMemeCheckResult(response.data);

      // Update status with analysis mode information
      const analysisMode = response.data.analysisMode || "unknown";
      const analysisTypeText = {
        text: "📝 Text Analysis",
        image: "🖼️ Image Analysis", 
        combined: "🎯 Combined Analysis",
        none: "❌ No Analysis",
        unknown: "❓ Analysis"
      }[analysisMode] || "❓ Analysis";

      if (!response.data.isMeme) {
        setPostStatusType("error");
        setPostStatus(
          `${analysisTypeText}: ${response.data.message || "That's not it, chief! This ain't meme-worthy content 😬"}`
        );
      } else {
        setPostStatusType("success");
        setPostStatus(
          `${analysisTypeText}: ${response.data.message || "YESSS! 🔥 This is prime meme material, ready to go viral!"}`
        );
      }
    } catch (error) {
      console.error("Error checking meme:", error);
      setPostStatus(error.response?.status === 429
        ? "The meme detector is out of free checks for now. Please try again later."
        : error.response?.data?.error || "Oops! The meme detector had a brain fart. Try again? 🤔");
      setPostStatusType("error");
      setMemeCheckResult(null);
    } finally {
      setIsCheckingMeme(false);
    }
  };

  const handleSubmit = async (e) => {
    e.preventDefault();

    if (isSubmitting || !memeCheckResult || !memeCheckResult.isMeme) {
      setPostStatus("Hold up! Make sure your content passes the vibe check first! ✋");
      setPostStatusType("error");
      return;
    }

    setIsSubmitting(true);
    try {
      setPostStatus("Uploading your masterpiece to the meme verse... 🚀");
      setPostStatusType("info");
      const response = await api.post("/Post/create", FormData, {
        headers: {
          "Content-Type": "application/json",
          Authorization: `Bearer ${localStorage.getItem("token")}`,
        },
      });

      console.log("Post created:", response.data);
      setPostStatus("BOOM! 💥 Your meme is live and ready to break the internet!");
      setPostStatusType("success");

      // Reset form
      setFormData({ content: "", image: "" });
      setUploadedImageData(null);
      setMemeCheckResult(null);
      
      await Promise.all([
        queryClient.invalidateQueries({ queryKey: enhancedFeedKeys.all }),
        queryClient.invalidateQueries({ queryKey: feedKeys.lists() }),
        queryClient.invalidateQueries({ queryKey: ["userPosts"] }),
      ]);
      onSuccess?.();
    } catch (error) {
      console.error("Error creating post:", error);
      if (error.response?.data?.error === "Non-meme content detected") {
        const analysisMode = error.response?.data?.analysisMode || "unknown";
        const analysisTypeText = {
          text: "📝 Text",
          image: "🖼️ Image", 
          combined: "🎯 Combined",
          unknown: "❓"
        }[analysisMode] || "❓";
        
        setPostStatus(`Post rejected! (${analysisTypeText} Analysis): Only fire memes allowed here! 🚫🔥`);
        setPostStatusType("error");
      } else {
        setPostStatus(error.response?.status === 429
          ? "The meme detector is out of free checks for now. Please try again later."
          : error.response?.data?.error || "Uh oh! Something went wrong. Even the memes are having tech issues 😅");
        setPostStatusType("error");
      }
    } finally {
      setIsSubmitting(false);
    }
  };

  // Handle image upload
  const handleImageUpload = (imageData) => {
    setUploadedImageData(imageData);
    setFormData((previous) => ({ ...previous, image: imageData.url }));
    setMemeCheckResult(null);
    setPostStatus("");
  };

  // Handle image removal
  const handleImageRemove = () => {
    setUploadedImageData(null);
    setFormData((previous) => ({ ...previous, image: "" }));
    setMemeCheckResult(null);
    setPostStatus("");
  };

return (
  <div className="max-w-2xl mx-auto p-4 sm:p-6 bg-base-100 rounded-lg shadow-md space-y-6">
    <h2 className="text-2xl font-bold text-center text-base-content">
      Time to Cook Up Some Fire Content 🔥
    </h2>

    {/* Meme Content */}
    <div>
      <label className="block text-sm font-medium text-base-content mb-1">
        Your Legendary Content ✨
      </label>
      <textarea
        className="textarea textarea-bordered w-full min-h-[6rem] sm:min-h-[7rem] resize-none text-base p-3"
        placeholder="Drop your spiciest meme or roast the day away... 🔥"
        value={FormData.content}
        disabled={isSubmitting || isCheckingMeme}
        onChange={(e) => {
          setFormData((previous) => ({ ...previous, content: e.target.value }));
          setMemeCheckResult(null);
          setPostStatus("");
        }}
      />
    </div>

    {/* Image Upload */}
    <div>
      <label className="block text-sm font-medium text-base-content mb-2">
        Add Visual Chaos (optional) 🎨
      </label>
      <ImageUpload
        onImageUpload={handleImageUpload}
        currentImageUrl={FormData.image}
        onImageRemove={handleImageRemove}
        disabled={isSubmitting || isCheckingMeme}
      />
      {uploadedImageData && (
        <div className="mt-2 text-xs text-base-content/60">
          <p>✅ Visual locked and loaded: {uploadedImageData.originalName}</p>
          <p>📏 {uploadedImageData.width}x{uploadedImageData.height} • {(uploadedImageData.size / 1024).toFixed(1)}KB</p>
        </div>
      )}
    </div>

    {/* Buttons */}
    <div className="flex flex-col gap-4 mt-4">
      {/* Check if Meme Button */}
      <div className="flex flex-col gap-1">
        <button
          type="button"
          onClick={handleMemeCheck}
          disabled={isCheckingMeme || isSubmitting || (!FormData.content.trim() && !FormData.image.trim())}
          className={`btn w-full text-base sm:text-lg font-semibold transition-all duration-200 ${
            isCheckingMeme || isSubmitting || (!FormData.content.trim() && !FormData.image.trim())
              ? "btn-disabled"
              : "btn-outline btn-primary hover:scale-105"
          }`}
        >
          {isCheckingMeme ? (
            <>
              <span className="loading loading-spinner loading-sm mr-2"></span>
              Checking...
            </>
          ) : (
            "Check the Vibe ✨"
          )}
        </button>
        {(!FormData.content.trim() && !FormData.image.trim()) && (
          <p className="text-sm text-base-content/60 pl-1">
            ✍️ Need some content first before we can verify the vibes!
          </p>
        )}
      </div>

      {/* Create Post Button */}
      <div className="flex flex-col gap-1">
        <button
          type="button"
          onClick={handleSubmit}
          disabled={isSubmitting || isCheckingMeme || !memeCheckResult || !memeCheckResult.isMeme}
          className={`btn w-full text-base sm:text-lg font-semibold transition-all duration-200 ${
            isSubmitting || isCheckingMeme || !memeCheckResult || !memeCheckResult.isMeme
              ? "btn-disabled"
              : "btn-primary hover:scale-105"
          }`}
        >
          {isSubmitting ? (
            <>
              <LoadingSpinner size="sm" label="Uploading post" />
              Posting...
            </>
          ) : "Drop the Fire 🚀"}
        </button>
        {(!memeCheckResult || !memeCheckResult.isMeme) && (
          <p className="text-sm text-base-content/60 pl-1">
            ✅ Get the vibe check approval first, then you can drop that fire!
          </p>
        )}
      </div>
    </div>

    {/* Status Alert */}
    {postStatus && (
      <div className="mt-6">
        <div
          className={`alert text-sm sm:text-base font-medium alert-${postStatusType}`}
        >
          <span>{postStatus}</span>
        </div>
      </div>
    )}
  </div>
);


};