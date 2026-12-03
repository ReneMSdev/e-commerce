/** @type {import('next').NextConfig} */
const nextConfig = {
    // Static export: every page renders in the browser, so the build is plain
    // files that Azure Static Web Apps serves without a server.
    output: 'export',
    // Pages build as page/index.html, which static hosts serve for /page and /page/.
    trailingSlash: true,
    images: {
        // Image optimization needs a Next.js server, which a static export doesn't have.
        unoptimized: true,
        remotePatterns: [
            {
                protocol: 'https',
                hostname: 'res.cloudinary.com',
                pathname: '**',
            },
            {
                protocol: 'https',
                hostname: 'raw.githubusercontent.com',
                pathname: '**',
            },
        ],
    },
};

export default nextConfig;
