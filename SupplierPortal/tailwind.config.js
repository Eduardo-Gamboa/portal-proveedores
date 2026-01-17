/** @type {import('tailwindcss').Config} */
module.exports = {
    content: ['./**/*.{razor,html}'],
    theme: {
        extend: {
            colors: {
                "turistore-dark-blue": '#00214A',
                "turistore-light-blue": '#1D3364',
                "turistore-light-blue-focus": '#1a2e5a',
                "turistore-gray": '#E4E4E4',
                "turistore-orange": '#E8891A',
                "turistore-green": '#008A00',
            }
        },
    },
    plugins: [],
}

