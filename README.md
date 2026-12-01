# Unity ML-Agents Navigation (PPO)

A 3D navigation task in Unity: a sphere agent learns to reach a randomly placed goal while avoiding box obstacles. It is trained with PPO using Unity ML-Agents (Release 23, Python package 1.1.0).

## Contents
- Assets/ - Unity scene and NavAgent.cs agent script
- config/ - YAML training configs, one per experiment
- results/ - TensorBoard logs and exported models
- Assets/NavAgent_hidden256.onnx - best trained model

## Task
- Observations: position, vector to goal, velocity (9 values)
- Actions: 2 continuous (force in X and Z)
- Rewards: progress toward the goal, +1 goal, -0.5 collision, -1 fall, small time penalty

## Experiments
Baseline plus one-at-a-time changes to learning rate, entropy coefficient, discount factor and network size. Compare them in TensorBoard:

    tensorboard --logdir results

## Training
    conda create -n mlagents python=3.10.12 -y
    conda activate mlagents
    pip install mlagents==1.1.0
    mlagents-learn config/nav_ppo.yml --run-id=ppo_base
    # press Play in the Unity Editor when prompted

## Requirements
- Unity 6 (6000.x) with ML-Agents package 4.x
- Python 3.10.12, mlagents 1.1.0

## Demo
Select the Agent, set Behavior Parameters > Behavior Type to Inference Only, assign the .onnx model, and press Play.
