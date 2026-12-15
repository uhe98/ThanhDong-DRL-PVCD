/** @type {import('next').NextConfig} */
const nextConfig = {
  experimental: {
    appDir: true,
  },
  images: {
    domains: [
      "localhost",
      "via.placeholder.com",
      "picsum.photos",
      "images.unsplash.com",
    ],
  },
};

export default nextConfig;
