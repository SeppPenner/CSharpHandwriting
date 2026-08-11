CSharpHandwriting
====================================

CSharpHandwriting is a Windows Forms application and a class library to run a handwriting recognition
in .Net. The library `NeuronalNetworkLibrary` contains the convolutional neuronal network, the
application `HandwrittenRecognition` is the user interface around it.

[![Build status](https://ci.appveyor.com/api/projects/status/l77q1a5mb64954qc?svg=true)](https://ci.appveyor.com/project/SeppPenner/csharphandwriting)
[![GitHub issues](https://img.shields.io/github/issues/SeppPenner/CSharpHandwriting.svg)](https://github.com/SeppPenner/CSharpHandwriting/issues)
[![GitHub forks](https://img.shields.io/github/forks/SeppPenner/CSharpHandwriting.svg)](https://github.com/SeppPenner/CSharpHandwriting/network)
[![GitHub stars](https://img.shields.io/github/stars/SeppPenner/CSharpHandwriting.svg)](https://github.com/SeppPenner/CSharpHandwriting/stargazers)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](https://raw.githubusercontent.com/SeppPenner/CSharpHandwriting/master/License.txt)
[![Blogger](https://img.shields.io/badge/Follow_me_on-blogger-orange)](https://franzhuber23.blogspot.de/)
[![Patreon](https://img.shields.io/badge/Patreon-F96854?logo=patreon&logoColor=white)](https://patreon.com/SeppPennerOpenSourceDevelopment)
[![PayPal](https://img.shields.io/badge/PayPal-00457C?logo=paypal&logoColor=white)](https://paypal.me/th070795)

This project is based on https://www.codeproject.com/Articles/143059/Neural-Network-for-Recognition-of-Handwritten-Di.

What you need to run it
-----------------------

The MNIST database is not part of this repository, the application asks for it on startup of a run:

1. `Database` in the menu opens two file dialogs per database, first the image file
   (`*.idx3-ubyte`), then the label file (`*.idx1-ubyte`). It asks twice, once for the training set
   and once for the testing set.
2. `Network parameters` in the menu loads a trained network (`*.nnt`). Without one the network starts
   with random weights and recognizes nothing useful. A network trained by the original author is in
   `Original/handwritten_character_recognition.zip` under `Data/nn23-12-2010.nnt`.
3. `Test` runs the recognition over the selected database, `Start back propagation` trains.

Known limitations
-----------------

* The recognition of characters out of a bitmap, which the article above describes, is not part of
  this port. Only the MNIST database files are read.
* Training was never run to completion here, so there are no accuracy numbers to quote.

Change history
--------------

See the [Changelog](https://github.com/SeppPenner/CSharpHandwriting/blob/master/Changelog.md).