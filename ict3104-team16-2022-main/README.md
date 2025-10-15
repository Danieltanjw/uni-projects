# ICT3104 Team 16 - Human-Object Interaction (HOI) Hub

## Project Overview

The ICT3104 Team 16 HOI Hub is an advanced machine learning project focused on Human-Object Interaction detection and analysis in smart home environments. This project combines computer vision, natural language processing, and interactive visualization to create an intelligent system for understanding and annotating human activities in video data.

## Features

### Core Capabilities
- **Video Activity Detection**: Automated detection of human activities in smart home videos
- **Interactive Video Player**: Custom video player with synchronized caption display
- **Dynamic Caption Generation**: Automatic generation of WebVTT captions from ML model predictions
- **Activity Classification**: Classification of 51 different human activities and interactions
- **Real-time Inference**: Machine learning model inference on video data
- **Data Visualization**: Interactive widgets for data exploration and analysis

### Smart Home Activities Supported
- **Daily Living Activities**: Enter, Walk, Sit down, Get up, Lay down
- **Kitchen Activities**: Make coffee/tea, Get water, Use fridge, Cook, Clean dishes
- **Technology Interaction**: Use laptop, Use tablet, Use telephone, Watch TV
- **Personal Care**: Take pills, Use glasses, Breakfast routines
- **Household Tasks**: Use drawer, Use cupboard, Wipe table, Dump in trash
- **And 30+ more detailed activity categories**

## Technology Stack

### Machine Learning & AI
- **Python 3.8+**: Core programming language
- **Jupyter Notebooks**: Interactive development environment
- **Computer Vision**: Video processing and activity detection
- **Deep Learning**: Neural networks for activity classification
- **Temporal Analysis**: Frame-by-frame activity recognition

### Data Processing
- **JSON Data Handling**: Activity annotations and model predictions
- **Video Processing**: MP4 video file analysis
- **Caption Generation**: WebVTT format for video subtitles
- **Frame-to-Time Conversion**: Temporal mapping for video analysis

### Interactive Interface
- **IPython Widgets**: Interactive dropdown menus and controls
- **HTML5 Video Player**: Custom video player with caption support
- **Base64 Encoding**: Efficient video data handling
- **Real-time Updates**: Dynamic content updates based on user selection

## Project Structure

```
ict3104-team16-2022-main/
├── 3104_hoi_hub_T16.ipynb          # Main project notebook
├── batchsize_maxvalue.ipynb        # Performance optimization analysis
├── README.md                       # Project documentation
├── all_labels.txt                  # Activity label mappings (51 activities)
├── smarthome_CS_51.json           # Model predictions and annotations
├── .gitignore                      # Git ignore configuration
└── data/
    ├── video/                      # Video dataset directory
    ├── data3/                      # Additional dataset
    └── pretrained_model/           # Pre-trained ML models
```

## Dataset Information

### Activity Labels
The system recognizes 51 different human activities:
- **ID 0-8**: Basic movements (Enter, Walk, Make coffee, Get water, etc.)
- **ID 9-20**: Object interactions (Table operations, pouring, stirring, etc.)
- **ID 21-30**: Appliance usage (Fridge, laptop, TV, etc.)
- **ID 31-40**: Personal care and eating activities
- **ID 41-50**: Cooking and cleaning activities

### Data Format
- **Video Files**: MP4 format in `data/video/` directory
- **Annotations**: JSON format with frame-level activity labels
- **Temporal Data**: Frame numbers converted to timestamp format (MM:SS.000)
- **Activity Mapping**: Text file linking activity IDs to descriptive labels

## Key Components

### 1. Interactive Video Player
- **Multi-format Support**: Handles various video formats
- **Caption Integration**: Synchronized WebVTT caption display
- **Dynamic Loading**: Real-time video switching via dropdown
- **Base64 Streaming**: Efficient video data encoding

### 2. Caption Generation System
```python
# Core functions:
- readCaptionFile(): Parse JSON activity annotations
- convertFrameToTime(): Convert frame numbers to timestamps
- formatCaptionFile(): Generate WebVTT caption files
- readReferenceFile(): Load activity label mappings
```

### 3. Machine Learning Pipeline
- **Data Exploration**: Video dataset analysis and visualization
- **Model Training**: HOI detection model development
- **Inference Engine**: Real-time activity prediction
- **Evaluation Metrics**: Model performance assessment

### 4. Activity Detection Framework
- **Temporal Modeling**: Frame-sequence analysis
- **Multi-class Classification**: 51 activity categories
- **Confidence Scoring**: Prediction reliability assessment
- **Post-processing**: Activity smoothing and refinement

## Getting Started

### Prerequisites
- Python 3.8 or higher
- Jupyter Notebook or JupyterLab
- Required Python packages:
  ```
  ipywidgets
  IPython
  json
  base64
  os
  io
  ```

### Installation

```bash
# Clone the repository
git clone [repository-url]
cd ict3104-team16-2022-main

# Install dependencies
pip install jupyter ipywidgets
pip install IPython

# Enable Jupyter widgets
jupyter nbextension enable --py widgetsnbextension

# Launch Jupyter Notebook
jupyter notebook
```

### Running the Project

1. **Open the Main Notebook**:
   ```bash
   jupyter notebook 3104_hoi_hub_T16.ipynb
   ```

2. **Prepare Data**:
   - Place video files in `data/video/` directory
   - Ensure `all_labels.txt` and `smarthome_CS_51.json` are in root directory

3. **Execute Cells Sequentially**:
   - Import libraries
   - Load and explore data
   - Generate captions
   - Run interactive video player
   - Perform inference and evaluation

### Using the Interactive Interface

1. **Video Selection**: Use the dropdown menu to select videos
2. **Caption Generation**: Captions are automatically generated for selected videos
3. **Video Playback**: Watch videos with synchronized activity captions
4. **Model Inference**: Run ML models on new video data
5. **Performance Analysis**: Evaluate model accuracy and performance

## Research Applications

### Smart Home Technology
- **Activity Monitoring**: Track daily living patterns
- **Health Assessment**: Monitor elderly care and rehabilitation
- **Home Automation**: Trigger actions based on detected activities
- **Security Systems**: Detect unusual or concerning behaviors

### Machine Learning Research
- **Activity Recognition**: Benchmark for HOI detection algorithms
- **Temporal Modeling**: Research on video sequence analysis
- **Multi-modal Learning**: Combine vision and language understanding
- **Real-world Datasets**: Test algorithms on authentic home environments

## Model Performance

### Evaluation Metrics
- **Activity Classification Accuracy**: Per-class and overall accuracy
- **Temporal Precision**: Frame-level detection accuracy
- **Inference Speed**: Real-time processing capabilities
- **Memory Efficiency**: Resource usage optimization

### Optimization Features
- **Batch Processing**: Efficient handling of multiple videos
- **Model Compression**: Reduced model size for deployment
- **Caching**: Improved performance through data caching
- **Parallel Processing**: Multi-threaded inference capabilities

## Development Features

### Jupyter Notebook Integration
- **Interactive Widgets**: Real-time parameter adjustment
- **Visualization Tools**: Data exploration and result analysis
- **Modular Design**: Reusable functions and components
- **Documentation**: Comprehensive inline documentation

### Extensibility
- **Plugin Architecture**: Easy addition of new activity types
- **Model Swapping**: Support for different ML architectures
- **Data Format Support**: Multiple input/output formats
- **API Integration**: RESTful API for external applications

## Contributing

We welcome contributions to improve the HOI Hub:

1. **Fork the Repository**: Create your own copy
2. **Create Feature Branch**: `git checkout -b feature/new-activity-type`
3. **Implement Changes**: Add new features or improvements
4. **Add Tests**: Ensure code quality and functionality
5. **Submit Pull Request**: Describe changes and benefits

### Development Guidelines
- Follow PEP 8 Python style guidelines
- Add comprehensive docstrings to functions
- Include unit tests for new features
- Update documentation for API changes

## Future Enhancements

### Planned Features
- **Real-time Video Streaming**: Live activity detection
- **Multi-camera Support**: Synchronized multi-view analysis
- **Mobile App Integration**: Smartphone-based monitoring
- **Cloud Deployment**: Scalable cloud-based inference
- **Advanced Visualizations**: 3D activity mapping and heatmaps

### Research Directions
- **Federated Learning**: Privacy-preserving model training
- **Few-shot Learning**: Rapid adaptation to new activities
- **Explainable AI**: Interpretable activity detection
- **Cross-domain Transfer**: Adaptation to different environments

## License

This project is developed as part of ICT3104 coursework. Please refer to your institution's academic policies regarding code sharing and usage.

## Acknowledgments

- **ICT3104 Course Team**: Academic guidance and support
- **Team 16 Members**: Collaborative development effort
- **Smart Home Research Community**: Dataset and methodology inspiration
- **Open Source Libraries**: IPython, Jupyter, and widget ecosystems

## Contact

For questions, suggestions, or collaboration opportunities, please contact the ICT3104 Team 16 development team through your course instructor or academic supervisor.