# AI-Powered CV Analysis & Candidate Matching System

**Ostim Technical University - Software Engineering Project** **Student:** Amro Adil  

---

## Project Overview

The **AI-Powered CV Analysis & Candidate Matching System** is an intelligent, automated pipeline designed to streamline the recruitment process. By leveraging Natural Language Processing (NLP) and Large Language Models (LLMs), the system parses unstructured resume data, extracts key qualifications, and semantically scores candidates against specific job descriptions. 

This project aims to eliminate manual CV screening, reduce human bias in early-stage recruitment, and highlight the most suitable candidates through mathematical similarity scoring.

---

## Key Features

* **Automated Document Parsing:** Robust extraction of text from common resume formats (PDF, DOCX) preserving document structure.
* **Intelligent Entity Extraction:** Identifies and categorizes crucial information such as Skills, Work Experience, Education, and Contact Details using AI.
* **Semantic Candidate Matching:** Utilizes vector embeddings to understand the contextual relationship between a candidate's profile and the target job description, moving beyond simple keyword matching.
* **Ranked Dashboard:** Presents recruiters with a sorted list of candidates based on their match percentage, complete with a breakdown of missing and matching skills.
* **Modern Web Interface:** A fast, responsive frontend for uploading documents and viewing analytics.

---

## Technology Stack

**Frontend Interface:**
* **Framework:** Next.js / React
* **Styling:** Tailwind CSS

**Backend & AI Engine:**
* **Language:** Python
* **NLP & Embeddings:** LangChain, SentenceTransformers (HuggingFace) / OpenAI API
* **Document Processing:** PyPDF2, pdfplumber, python-docx
* **API Layer:** FastAPI (for high-performance serving of the AI models to the frontend)

---

## System Architecture

1. **Ingestion:** The user uploads one or multiple CVs alongside a target Job Description (JD) via the React frontend.
2. **Parsing:** The Python backend extracts raw text from the documents.
3. **Processing:** Text is cleaned and passed through an NLP pipeline to extract structured data (JSON format containing skills, experience, etc.).
4. **Embedding:** Both the extracted CV features and the JD are converted into high-dimensional vector embeddings.
5. **Scoring:** Cosine similarity is calculated between the CV embeddings and the JD embeddings to generate a final "Fit Score" (0-100%).
6. **Delivery:** The FastAPI backend returns the ranked list and analytical breakdown to the frontend dashboard.

---

## Installation & Setup

### Prerequisites
* Python 3.9+
* Node.js & npm (for the frontend)

### Backend Setup
1. Open a terminal in the backend directory.
2. Create and activate a virtual environment:
   ```bash
   python -m venv venv
   source venv/Scripts/activate
   ```
3. Install the required Python dependencies:
   ```bash
   pip install -r requirements.txt
   ```
4. Start the FastAPI server:
   ```bash
   uvicorn main:app --reload
   ```

### Frontend Setup
1. Open a terminal in the frontend directory.
2. Install Node dependencies:
   ```bash
   npm install
   ```
3. Start the development server:
   ```bash
   npm run dev
   ```
3. Install the required Python dependencies:
   ```bash
   pip install -r requirements.txt
Start the FastAPI server:

Bash
uvicorn main:app --reload
Frontend Setup
Open a terminal in the frontend directory.

Install Node dependencies:

Bash
npm install
Start the development server:

Bash
npm run dev
Usage Guide
Open your browser and navigate to http://localhost:3000.

Paste the Job Description into the designated text area.

Use the drag-and-drop zone to upload candidate CVs (.pdf or .docx).

Click "Run Analysis".

The system will process the documents and display a ranked leaderboard of candidates, along with a radar chart visualizing their skill matches.