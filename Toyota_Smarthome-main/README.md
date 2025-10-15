# Toyota Smarthome Untrimmed (TSU) - Computer Vision & Activity Detection

![](/Images/logo.png)

A comprehensive computer vision research project focused on real-world human activity detection in smart home environments. This repository contains implementation of advanced action detection algorithms, pose estimation, and temporal modeling for the Toyota Smarthome Untrimmed (TSU) dataset.

## Project Overview

The Toyota Smarthome Untrimmed project addresses the challenging problem of detecting and recognizing human activities in realistic, untrimmed video sequences captured in smart home environments. Unlike controlled datasets, TSU provides real-world scenarios with natural human behavior, making it ideal for developing robust activity recognition systems.

## Features

### Core Capabilities
- **Real-world Activity Detection**: Advanced algorithms for detecting human activities in untrimmed videos
- **Multi-view Analysis**: Support for joint-view and balanced dataset versions
- **Pose Estimation**: Human pose detection and tracking capabilities
- **Temporal Modeling**: Sophisticated temporal analysis for activity recognition
- **Feature Extraction**: Comprehensive feature extraction pipeline

### Dataset Variants
- **Standard TSU**: Original untrimmed video dataset
- **Joint-view TSU**: Multi-camera perspective analysis
- **Balanced TSU**: Balanced distribution for improved training

### Visualization Tools
- **Pose Visualization**: Interactive visualization of human pose data
- **Activity Timeline**: Temporal visualization of detected activities
- **Multi-view Display**: Synchronized multi-camera view analysis

## Technology Stack

- **Computer Vision**: OpenCV, MediaPipe
- **Deep Learning**: PyTorch/TensorFlow for neural networks
- **Action Detection**: I3D (Inflated 3D ConvNet) architecture
- **Pose Estimation**: Advanced pose detection algorithms
- **Data Processing**: Python-based pipeline for video analysis
- **Visualization**: Custom tools for pose and activity visualization

## Research Applications

### Smart Home Monitoring
- **Elderly Care**: Monitor daily activities for health assessment
- **Security Systems**: Detect unusual or suspicious activities
- **Energy Management**: Optimize home automation based on activity patterns
- **Healthcare**: Track rehabilitation progress and mobility

### Computer Vision Research
- **Activity Recognition**: Benchmark for activity detection algorithms
- **Temporal Modeling**: Research on long-term temporal dependencies
- **Multi-view Learning**: Cross-camera activity understanding
- **Real-world Robustness**: Testing algorithms on realistic scenarios

## Project Structure

```
Toyota_Smarthome-main/
├── pipline/
│   ├── I3D/                    # I3D model implementation
│   ├── data/                   # Dataset utilities
│   ├── models.py               # Neural network models
│   ├── train.py                # Training scripts
│   ├── run_PDAN.sh            # Execution scripts
│   ├── apmeter.py             # Average precision metrics
│   └── meter.py               # Performance measurement
├── Tools/
│   ├── Pose_Visualization/     # Pose visualization tools
│   └── README.md              # Tools documentation
├── Other_version/
│   ├── Balanced_TSU/          # Balanced dataset version
│   ├── Joint_view_TSU/        # Multi-view dataset
│   └── Images/                # Sample visualizations
└── Images/
    ├── logo.png               # Project logo
    └── README.md              # Image documentation
```

## Dataset Information

The Toyota Smarthome Untrimmed dataset provides:

- **Real-world Videos**: Authentic smart home environment recordings
- **Untrimmed Sequences**: Natural, unedited video streams
- **Multiple Activities**: Diverse set of daily living activities
- **Pose Annotations**: Detailed human pose keypoint data
- **Multi-camera Setup**: Different viewing angles and perspectives

**Dataset Access**: Request access through the [official project page](https://project.inria.fr/toyotasmarthome/)

## Key Components

### 1. Action Detection Pipeline
- **Feature Extraction**: Extract spatial and temporal features from video
- **Temporal Modeling**: Model long-term dependencies in activity sequences
- **Classification**: Classify detected activities into predefined categories
- **Post-processing**: Refine detection results and remove false positives

### 2. I3D Architecture
- **3D Convolutions**: Capture spatial and temporal information simultaneously
- **Inflated Filters**: Extend 2D architectures to 3D for video analysis
- **Pre-trained Models**: Leverage ImageNet pre-training for better performance
- **Fine-tuning**: Adapt models to smart home activity recognition

### 3. Pose Visualization Tools
- **Real-time Rendering**: Visualize pose estimation results in real-time
- **Multi-person Support**: Handle multiple people in the same scene
- **Temporal Tracking**: Track pose changes over time
- **Export Capabilities**: Save visualizations for analysis

## Getting Started

### Prerequisites
- Python 3.7+
- PyTorch or TensorFlow
- OpenCV
- NumPy, SciPy
- Matplotlib for visualization

### Installation

```bash
# Clone the repository
git clone [repository-url]
cd Toyota_Smarthome-main

# Install dependencies
pip install -r requirements.txt

# Request dataset access
# Visit: https://project.inria.fr/toyotasmarthome/
```

### Running the Pipeline

```bash
# Navigate to pipeline directory
cd pipline

# Run the action detection pipeline
bash run_PDAN.sh

# Or run training
python train.py --config config.yaml
```

### Using Visualization Tools

```bash
# Navigate to tools directory
cd Tools/Pose_Visualization

# Run pose visualization
python visualize_poses.py --input [video_path]
```

## Performance Metrics

The system uses comprehensive evaluation metrics:

- **Average Precision (AP)**: Implemented in `apmeter.py`
- **Temporal IoU**: Measure temporal overlap accuracy
- **Classification Accuracy**: Activity recognition performance
- **Detection Rate**: Activity detection sensitivity

## Research Impact

This project contributes to:

- **Real-world AI**: Bridging the gap between lab and real-world performance
- **Smart Home Technology**: Enabling intelligent home automation
- **Healthcare Applications**: Supporting aging-in-place and rehabilitation
- **Computer Vision Research**: Advancing activity recognition algorithms

## Citation

If you use this repository or the TSU dataset in your research, please cite:

```bibtex
@article{dai2022toyota,
  title={Toyota smarthome untrimmed: Real-world untrimmed videos for activity detection},
  author={Dai, Rui and Das, Srijan and Sharma, Saurav and Minciullo, Luca and Garattoni, Lorenzo and Bremond, Francois and Francesca, Gianpiero},
  journal={IEEE Transactions on Pattern Analysis and Machine Intelligence},
  year={2022},
  publisher={IEEE}
}
```

## Contributing

We welcome contributions to improve the codebase:

1. Fork the repository
2. Create a feature branch
3. Implement improvements or bug fixes
4. Add tests and documentation
5. Submit a pull request

## License

This project is released under the terms specified by the original research team. Please refer to the [official project page](https://project.inria.fr/toyotasmarthome/) for licensing information.

## Acknowledgments

- Toyota Research Institute for dataset provision
- INRIA research team for algorithm development
- Computer vision community for ongoing research support
