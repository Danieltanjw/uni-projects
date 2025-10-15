# ITP NLP - Document Processing & Labeling System

An intelligent document processing system that leverages Natural Language Processing and BERT models to automatically analyze, extract, and label content from PDF documents. This system provides a web-based interface for document management and AI-powered content analysis.

## Features

### Core Functionality
- **PDF Document Processing**: Upload and process PDF files for content extraction
- **BERT Model Integration**: Advanced NLP using pre-trained BERT models for text analysis
- **Automatic Labeling**: AI-powered content categorization and labeling
- **Image Extraction**: Extract and display images from PDF documents
- **Interactive Web Interface**: User-friendly web application for document management

### Document Management
- **PDF Upload System**: Secure file upload with validation
- **Document Library**: Browse and manage uploaded documents
- **Image Gallery**: View extracted images with pagination
- **Search Functionality**: Find specific documents and content

### AI-Powered Analysis
- **Content Classification**: Automatic document categorization
- **Text Extraction**: Extract and process textual content from PDFs
- **Label Generation**: AI-generated labels based on document content
- **Model Checkpoints**: Persistent model state for consistent results

## Technology Stack

- **Backend**: Flask (Python)
- **AI/ML**: BERT (Bidirectional Encoder Representations from Transformers)
- **Document Processing**: PDF parsing and image extraction libraries
- **Frontend**: HTML5, CSS3, JavaScript
- **Model Management**: TensorFlow/PyTorch checkpoints
- **File Handling**: Secure file upload and storage

## Prerequisites

- Python 3.7 (64-bit) - **Required for model compatibility**
- pip package manager
- Virtual environment (recommended)
- Sufficient disk space for model files (~500MB+)

## Installation & Setup

### 1. Python Installation

Download and install Python 3.7 (64-bit):
```
https://www.python.org/ftp/python/3.7.9/python-3.7.9-amd64.exe
```

**Important**: Ensure Python 3.7 is set in your PATH before Microsoft Store Python versions.

### 2. Clone Repository

```bash
git clone https://github.com/1902641/ITP_NLP
cd ITP_NLP
```

### 3. Virtual Environment Setup

```bash
# Create virtual environment (first time only)
python -m venv ./venv

# Activate virtual environment
# Windows:
venv\Scripts\activate
# macOS/Linux:
source venv/bin/activate

# Deactivate when done:
# deactivate
```

### 4. Install Dependencies

```bash
python -m pip install -r requirements.txt
```

### 5. Model Setup

**Critical Step**: Extract the BERT model files

1. Navigate to `ITP_NLP/NLP/nlp_model/bert_model/`
2. Locate `model.ckpt-19.zip.001` (or `model.ckpt-21.zip.001`)
3. Extract using 7zip or similar archive tool
4. Ensure extracted files remain in the `bert_model` directory

### 6. Run the Application

```bash
python run.py
```

Access the application at: `http://localhost:5000`

## Project Structure

```
ITP_NLP-main/
├── NLP/
│   ├── nlp_model/
│   │   └── bert_model/          # BERT model checkpoints
│   ├── static/                  # CSS, JS, images
│   ├── templates/               # HTML templates
│   ├── csvReader.py            # CSV data processing
│   ├── pdfManagement.py        # PDF handling logic
│   └── routes.py               # Flask routes
├── run.py                      # Application entry point
├── requirements.txt            # Python dependencies
└── readme.md                   # This file
```

## Key Features Explained

### Document Processing Pipeline
1. **Upload**: Users upload PDF documents through the web interface
2. **Extraction**: System extracts text and images from PDFs
3. **Analysis**: BERT model processes extracted content
4. **Labeling**: AI generates relevant labels and categories
5. **Display**: Results presented in organized, searchable format

### BERT Model Integration
- Pre-trained BERT model for advanced text understanding
- Checkpoint-based model persistence
- Optimized for document classification tasks
- Support for custom fine-tuning

### Web Interface Features
- **Label Page**: 
  - Paginated image display from processed documents
  - Clickable PDF list for quick navigation
  - Dynamic label generation based on selected documents
  - Real-time content analysis

## Model Information

The system uses BERT (Bidirectional Encoder Representations from Transformers) for NLP tasks:

- **Model Type**: Pre-trained BERT checkpoint
- **Storage**: Compressed and split due to size limitations
- **Location**: `NLP/nlp_model/bert_model/`
- **Format**: TensorFlow/PyTorch checkpoint files
- **Size**: ~500MB+ when extracted

## Troubleshooting

### Common Issues

1. **Python Version Conflicts**:
   - Ensure Python 3.7 (64-bit) is installed and in PATH
   - Check: `python --version`

2. **Model Extraction Issues**:
   - Use 7zip or WinRAR to extract model files
   - Ensure all parts are in the same directory
   - Verify extracted files are in `bert_model` folder

3. **Dependency Issues**:
   - Activate virtual environment before installing
   - Update pip: `python -m pip install --upgrade pip`
   - Try installing dependencies individually if batch install fails

4. **File Upload Errors**:
   - Check file permissions in upload directory
   - Ensure sufficient disk space
   - Verify PDF file is not corrupted

## Development Notes

- Model checkpoints are version-controlled separately due to size
- PDF processing may take time for large documents
- BERT inference requires adequate system memory
- Consider GPU acceleration for faster processing

## Contributing

This project was developed as part of university coursework. For contributions:

1. Fork the repository
2. Create a feature branch
3. Test thoroughly with various PDF types
4. Submit pull request with detailed description

## License

This project is for educational purposes as part of university coursework.

